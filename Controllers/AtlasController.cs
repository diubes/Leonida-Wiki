using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class AtlasController(AppDbContext db) : Controller
{
    // Координаты в процентах на условной схеме, а не игровые координаты.
    private static readonly (string Key, int X, int Y)[] Places =
    [
        ("vice", 74, 63), ("keys", 48, 89), ("grass", 50, 67),
        ("port", 28, 47), ("ambrosia", 57, 39), ("kalaga", 40, 16)
    ];

    [HttpGet("/atlas/{place:alpha?}", Name = "Atlas")]
    public IActionResult Index(string? place)
    {
        var articles = db.Articles.Where(a => a.Category == "Локации").OrderBy(a => a.Id).ToList();
        var pins = new List<Pin>();
        foreach (var (key, x, y) in Places)
        {
            if (articles.FirstOrDefault(a => a.Image == key) is Article article)
                pins.Add(new Pin(article, x, y));
        }
        var selected = place == null ? pins.FirstOrDefault()
            : pins.FirstOrDefault(p => p.Article.Image == place);
        if (place != null && selected == null) return NotFound();
        ViewBag.Title = selected == null ? "Атлас" : $"Атлас · {selected.Article.Title}";
        return View(new Atlas(pins, selected));
    }
}
