using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;

namespace WebApplication2.Controllers;

[Authorize(Roles = "Admin")]
public abstract class AdminControllerBase : Controller { }

public class ManageController(AppDbContext db) : AdminControllerBase
{
    [HttpGet("/manage")]
    public IActionResult Index()
    {
        ViewBag.Title = "Админ-панель";
        return View(new Dictionary<string, (string Label, int Count)>
        {
            ["articles"] = ("Статьи", db.Articles.Count()),
            ["products"] = ("Товары", db.Products.Count()),
            ["members"] = ("Пользователи", db.Members.Count()),
            ["orders"] = ("Заказы", db.Orders.Count()),
            ["lines"] = ("Позиции заказов", db.Lines.Count())
        });
    }
}
