using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class StoreController(AppDbContext db) : Controller
{
    [HttpGet("/shop")]
    public IActionResult Index(string? category, string? sort, string? q)
    {
        q = q?.Trim();
        if (sort is not ("asc" or "desc" or "name")) sort = null;
        ViewBag.Title = "Магазин";
        ViewBag.Category = category;
        ViewBag.Sort = sort;
        ViewBag.Query = q;
        var counts = db.ProductCategories.GroupBy(x => x.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() }).ToDictionary(x => x.Category, x => x.Count);
        ViewBag.Counts = Product.Categories.ToDictionary(name => name, name => counts.GetValueOrDefault(name));
        ViewBag.TotalCount = db.Products.Count();
        var query = db.Products.AsNoTracking().Include(p => p.Section).AsQueryable();
        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Section != null && p.Section.Category == category);
        // Сравнение кириллицы без учёта регистра не зависит от настроек SQLite.
        var list = query.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(q))
            list = list.Where(p => p.Name.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase));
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
        if (db.Products.Find(id) is not Product p) return NotFound();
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
    public IActionResult Set(int id, int quantity)
    {
        var cart = Basket.Read(HttpContext.Session);
        if (!ModelState.IsValid || !Request.Form.ContainsKey("quantity") ||
            quantity is < 0 or > 99 || !cart.ContainsKey(id)) return BadRequest();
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
            Basket.Write(HttpContext.Session, lines.ToDictionary(x => x.ProductId, x => x.Quantity));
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
            Total = lines.Sum(x => x.Subtotal)
        });
    }

    [Authorize, HttpPost("/checkout")]
    public IActionResult Checkout(CheckoutForm form)
    {
        using var tx = db.Database.BeginTransaction();
        var lines = GetLines();
        if (lines.Count == 0 || lines.Sum(l => l.Subtotal) != form.Total)
        {
            TempData["Message"] = "Корзина изменилась. Проверьте сумму перед оформлением.";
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
        Basket.Write(HttpContext.Session, []);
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
