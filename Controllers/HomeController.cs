using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public record GuideSection(string Key, string Category, string Cover);

public class HomeController(AppDbContext db) : Controller
{
    private static readonly GuideSection[] Sections =
    [
        new("people", Article.Categories[0], "dre-wide"),
        new("places", Article.Categories[1], "keys"),
        new("vehicles", Article.Categories[2], "car-wide")
    ];

    private IQueryable<Article> Articles => db.Articles.AsNoTracking().OrderBy(a => a.Id);

    public IActionResult Legacy() => RedirectToAction(nameof(Index));

    [Route("/status/{code:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Status(int code)
    {
        code = code is 400 or 404 or 405 or 500 ? code : 404;
        Response.StatusCode = code;
        ViewBag.Title = code == 404 ? "Страница не найдена" : "Не удалось выполнить запрос";
        return View(code);
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        var counts = db.Articles.GroupBy(a => a.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToDictionary(g => g.Category, g => g.Count);
        ViewBag.Title = "Мир GTA VI";
        ViewBag.Count = counts.Values.Sum();
        ViewBag.Sections = Sections;
        ViewBag.SectionCounts = counts;
        return View(Articles.Take(4).ToList());
    }

    [HttpGet("/wiki")]
    public IActionResult Wiki(string? q, string? category, bool saved = false)
        => ShowList(q, category, saved);

    [HttpGet("/guide/{section:alpha}/{topic:alpha?}", Name = "Guide")]
    public IActionResult Section(string section, [FromRoute] string? topic, string? q)
    {
        var current = Sections.FirstOrDefault(s => s.Key == section.ToLowerInvariant());
        if (current == null) return NotFound();
        if (topic == null) return ShowList(q, current.Category, false, current);

        var key = topic.ToLowerInvariant();
        var article = Articles.FirstOrDefault(a => a.Category == current.Category && a.Image == key);
        if (!string.IsNullOrWhiteSpace(q))
            ViewBag.BackToList = Url.RouteUrl("Guide", new { section = current.Key, topic = "", q });
        return article == null ? NotFound() : ShowArticle(article);
    }

    private IActionResult ShowList(string? q, string? category, bool saved, GuideSection? current = null)
    {
        q = q?.Trim();
        if (q?.Length > 100) q = q[..100];
        var query = Articles;
        if (!string.IsNullOrEmpty(category)) query = query.Where(a => a.Category == category);
        var list = query.ToList();
        if (current != null)
        {
            // Администратор может повторить иллюстрацию. Короткий адрес ведёт к первой
            // статье, остальные получают собственные ссылки /wiki/{id}.
            ViewBag.TopicIds = list.DistinctBy(a => a.Image).Select(a => a.Id).ToHashSet();
            ViewBag.Section = current;
        }
        ViewBag.Sections = Sections;
        ViewBag.Title = saved ? "Закладки" : current?.Category ?? "Энциклопедия";
        ViewBag.Saved = saved;
        ViewBag.Query = q;
        ViewBag.Category = category;
        if (!string.IsNullOrWhiteSpace(q))
        {
            // SQLite различает регистр кириллицы. Сравниваем текст выбранного раздела в C#.
            var words = Normalize(q).Split([' ', '-', '–', '—', '\t'], StringSplitOptions.RemoveEmptyEntries)
                .Distinct().ToArray();

            int Matches(string text) => words.Count(Normalize(text).Contains);
            list = list.Where(a => words.Length > 0 &&
                    Matches($"{a.Title} {a.Original} {a.Intro} {a.Body}") == words.Length)
                .OrderByDescending(a => Matches($"{a.Title} {a.Original}")).ToList();

            // Делим текст по концам предложений и выбираем лучшее совпадение для карточки.
            ViewBag.Previews = list.ToDictionary(a => a.Id, a =>
                Regex.Split($"{a.Intro}\n{a.Body}", @"(?<=[.!?])\s+|\n+").MaxBy(Matches));
        }
        return View("Wiki", list);
    }

    private static string Normalize(string text) => text.ToLowerInvariant().Replace('ё', 'е');

    [HttpGet("/wiki/{id:int:min(1)}")]
    public IActionResult Read(int id, string? q, string? category, bool saved = false)
    {
        var article = db.Articles.Find(id);
        if (saved || !string.IsNullOrWhiteSpace(q) || !string.IsNullOrEmpty(category))
        {
            ViewBag.FromSaved = saved;
            ViewBag.BackToList = Url.Action(nameof(Wiki), new { q, category, saved = saved ? "true" : null });
        }
        return article == null ? NotFound() : ShowArticle(article);
    }

    private IActionResult ShowArticle(Article article)
    {
        ViewBag.Title = article.Title;
        ViewBag.Section = Sections.FirstOrDefault(s => s.Category == article.Category);
        ViewBag.Related = Articles.Where(a => a.Id != article.Id)
            .OrderByDescending(a => a.Category == article.Category).ThenBy(a => a.Id).Take(4).ToList();
        return View("Read", article);
    }

    [HttpGet("/gallery")]
    public IActionResult Gallery(string? category)
    {
        ViewBag.Title = "Галерея";
        ViewBag.Category = category;
        return View(Articles.Where(a => category == null || a.Category == category)
            .AsEnumerable().DistinctBy(a => a.Image).ToList());
    }

    [HttpGet("/random")]
    public IActionResult Surprise()
    {
        var ids = Articles.Select(a => a.Id).ToList();
        return ids.Count == 0 ? Redirect("/wiki") :
            RedirectToAction(nameof(Read), new { id = ids[Random.Shared.Next(ids.Count)] });
    }
}
