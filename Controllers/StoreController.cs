using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class StoreController(AppDbContext db) : Controller
{
    // Для локального сайта запросы к корзине выполняются по очереди.
    // Иначе два быстрых подтверждения успеют прочитать одну и ту же сессию.
    private static readonly SemaphoreSlim CartLock = new(1, 1);

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.ActionDescriptor.RouteValues["action"] is not
            (nameof(Add) or nameof(Set) or nameof(Cart) or nameof(Review) or nameof(Checkout)))
        {
            await next();
            return;
        }
        await CartLock.WaitAsync(HttpContext.RequestAborted);
        try
        {
            await next();
            await HttpContext.Session.CommitAsync();
        }
        finally { CartLock.Release(); }
    }

    [HttpGet("/shop")]
    public IActionResult Index(string? category, string? sort, string? q)
    {
        q = q?.Trim();
        if (q?.Length > 100) q = q[..100];
        if (!Product.Categories.Contains(category)) category = null;
        if (sort is not ("asc" or "desc" or "name")) sort = null;
        ViewBag.Title = "Магазин";
        ViewBag.Category = category;
        ViewBag.Sort = sort;
        ViewBag.Query = q;
        // Счётчики разделов учитывают поиск, который сохранится при переключении.
        var matches = db.Products.AsNoTracking().Include(p => p.Section).ToList();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var words = q.ToLowerInvariant().Replace('ё', 'е').Split(' ', StringSplitOptions.RemoveEmptyEntries);
            matches = matches.Where(p => words.All(p.Name.ToLowerInvariant().Replace('ё', 'е').Contains)).ToList();
        }
        ViewBag.TotalCount = matches.Count;
        ViewBag.Counts = Product.Categories.ToDictionary(name => name, name => matches.Count(p => p.Category == name));
        var list = matches.AsEnumerable();
        if (!string.IsNullOrEmpty(category))
            list = list.Where(p => p.Section != null && p.Section.Category == category);
        list = sort switch
        {
            "asc" => list.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "desc" => list.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "name" => list.OrderBy(p => p.Name).ThenBy(p => p.Id),
            _ => list.OrderBy(p => p.Id)
        };
        var products = list.ToList();
        ViewBag.Products = products;
        return View(products);
    }

    // Шаблон именованного маршрута Product находится в Program.cs.
    [HttpGet]
    public IActionResult Details(int id, string? category, string? sort, string? q)
    {
        if (db.Products.AsNoTracking().Include(p => p.Section).SingleOrDefault(p => p.Id == id)
            is not Product product) return NotFound();
        ViewBag.Category = category;
        ViewBag.Sort = sort;
        ViewBag.Query = q;
        ViewBag.Title = product.Name;
        return View(product);
    }

    [HttpPost("/cart/add/{id:int:min(1)}")]
    public IActionResult Add(int id, string? returnUrl)
    {
        if (db.Products.Find(id) is not Product p)
        {
            TempData["Message"] = "Этот товар больше не продаётся. Выбери другой в каталоге.";
            return RedirectToAction(nameof(Index));
        }
        var cart = Basket.Read(HttpContext.Session);
        if (cart.GetValueOrDefault(id) >= 99) TempData["Message"] = "Можно добавить до 99 штук.";
        else
        {
            cart[id] = cart.GetValueOrDefault(id) + 1;
            Basket.Write(HttpContext.Session, cart);
            TempData["Added"] = p.Name;
        }
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/cart");
    }

    [HttpPost("/cart/set/{id:int:min(1)}")]
    public IActionResult Set(int id, int quantity, string? revision)
    {
        var cart = Basket.Read(HttpContext.Session);
        if (!ModelState.IsValid || !Request.Form.ContainsKey("quantity") ||
            quantity is < 0 or > 99) return BadRequest();
        if (!cart.ContainsKey(id) || revision != Basket.Revision(HttpContext.Session))
        {
            TempData["Message"] = "Корзина изменилась в другой вкладке. Проверь количество товаров.";
            return RedirectToAction(nameof(Cart));
        }
        if (quantity == 0) cart.Remove(id);
        else cart[id] = quantity;
        Basket.Write(HttpContext.Session, cart);
        return RedirectToAction(nameof(Cart));
    }

    private List<OrderLine> GetLines()
    {
        var cart = Basket.Read(HttpContext.Session);
        var ids = cart.Keys.ToArray();
        var lines = db.Products.Where(p => ids.Contains(p.Id)).ToList()
            .Select(p => new OrderLine { ProductId = p.Id, Product = p, UnitPrice = p.Price, Quantity = cart[p.Id] })
            .ToList();
        if (lines.Count != cart.Count)
        {
            Basket.Write(HttpContext.Session, lines.ToDictionary(x => x.ProductId, x => x.Quantity));
            TempData["Message"] = "Недоступные товары убраны из корзины. Проверь состав заказа.";
        }
        return lines;
    }

    [HttpGet("/cart")]
    public IActionResult Cart()
    {
        ViewBag.Title = "Корзина";
        return View(GetLines());
    }

    private int CurrentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [Authorize, HttpGet("/checkout")]
    public IActionResult Review()
    {
        var lines = GetLines();
        if (lines.Count == 0) return RedirectToAction(nameof(Cart));
        ViewBag.Title = "Оформление заказа";
        return View(new CheckoutForm
        {
            Customer = User.Identity!.Name!, Lines = lines,
            Total = lines.Sum(x => x.Subtotal), Snapshot = Basket.Snapshot(HttpContext.Session, lines)
        });
    }

    [Authorize, HttpPost("/checkout")]
    public IActionResult Checkout(CheckoutForm form)
    {
        var session = HttpContext.Session;
        if (session.GetString("order.snapshot") == form.Snapshot &&
            session.GetInt32("order.id") is int previous &&
            db.Orders.Any(o => o.Id == previous && o.MemberId == CurrentId))
            return RedirectToAction(nameof(Receipt), new { id = previous });

        using var tx = db.Database.BeginTransaction();
        var lines = GetLines();
        if (lines.Count == 0 || lines.Sum(l => l.Subtotal) != form.Total ||
            Basket.Snapshot(session, lines) != form.Snapshot)
        {
            TempData["Message"] = "Корзина изменилась. Проверь товары, количество и сумму.";
            return RedirectToAction(nameof(Cart));
        }
        if (!Order.Points.Contains(form.Pickup)) ModelState.AddModelError("Pickup", "Выберите пункт выдачи.");
        if (!ModelState.IsValid)
        {
            ViewBag.Title = "Оформление заказа";
            form.Lines = lines;
            return View("Review", form);
        }
        var order = new Order { Customer = form.Customer.Trim(), Pickup = form.Pickup,
            Lines = lines, MemberId = CurrentId };
        db.Orders.Add(order);
        db.SaveChanges();
        tx.Commit();
        Basket.Write(session, []);
        session.SetString("order.snapshot", form.Snapshot);
        session.SetInt32("order.id", order.Id);
        TempData["Confirmed"] = order.Id;
        return RedirectToAction(nameof(Receipt), new { order.Id });
    }

    [Authorize, HttpGet("/orders/{id:int:min(1)}")]
    public IActionResult Receipt(int id)
    {
        var order = db.Orders.Include(o => o.Lines).ThenInclude(l => l.Product)
            .SingleOrDefault(o => o.Id == id && o.MemberId == CurrentId);
        if (order == null) return NotFound();
        ViewBag.Title = $"Заказ №{id}";
        return View(order);
    }

    [Authorize, HttpPost("/orders/{id:int:min(1)}/cancel")]
    public IActionResult Cancel(int id)
    {
        var changed = db.Orders.Where(o => o.Id == id && o.MemberId == CurrentId && o.Status == "Новый")
            .ExecuteUpdate(u => u.SetProperty(o => o.Status, "Отменён"));
        TempData["Message"] = changed == 1 ? "Заказ отменён" : "Отменить можно только новый заказ.";
        return RedirectToAction(nameof(Receipt), new { id });
    }
}
