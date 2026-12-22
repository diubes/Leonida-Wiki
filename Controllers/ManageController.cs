using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;

namespace WebApplication2.Controllers;

public class ManageController(AppDbContext db) : AdminControllerBase
{
    [HttpGet("/manage")]
    public IActionResult Index()
    {
        ViewBag.Title = "Админ-панель";
        return View(new Dictionary<string, int>
        {
            ["articles"] = db.Articles.Count(),
            ["products"] = db.Products.Count(),
            ["productcategories"] = db.ProductCategories.Count(),
            ["members"] = db.Members.Count(),
            ["orders"] = db.Orders.Count(),
            ["lines"] = db.Lines.Count()
        });
    }
}
