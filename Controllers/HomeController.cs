using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    private IEnumerable<Article> Articles => db.Articles.OrderBy(a => a.Id);

    [HttpGet("/")]
    public IActionResult Index()
    {
        ViewBag.Title = "Мир GTA VI";
        ViewBag.Count = Articles.Count();
        return View(Articles.Take(4).ToList());
    }

    [HttpGet("/wiki")]
    public IActionResult Wiki(string? q, string? category, bool saved = false)
    {
        ViewBag.Title = saved ? "Закладки" : "Энциклопедия";
        ViewBag.Saved = saved;
        ViewBag.Query = q;
        ViewBag.Category = category;
        var list = Articles;
        if (!string.IsNullOrEmpty(category)) list = list.Where(a => a.Category == category);
        if (!string.IsNullOrWhiteSpace(q))
            list = list.Where(a => $"{a.Title} {a.Original} {a.Intro} {a.Body}".Contains(q.Trim(), StringComparison.OrdinalIgnoreCase));
        return View(list.ToList());
    }

    [HttpGet("/wiki/{id:int:min(1)}")]
    public IActionResult Read(int id)
    {
        var item = db.Articles.Find(id);
        if (item == null) return NotFound();
        ViewBag.Title = item.Title;
        ViewBag.Related = Articles.Where(a => a.Id != id).OrderByDescending(a => a.Category == item.Category).Take(4).ToList();
        return View(item);
    }

    [HttpGet("/random")]
    public IActionResult Surprise()
    {
        var item = Articles.OrderBy(_ => Random.Shared.Next()).FirstOrDefault();
        return item == null ? Redirect("/wiki") : RedirectToAction(nameof(Read), new { item.Id });
    }
}
