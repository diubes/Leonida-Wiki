using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class ArticlesController(AppDbContext db) : CrudController<Article>(db, "Статьи")
{
    protected override string Summary(Article a) => $"{a.Title} · {a.Category}";
    protected override string? ValidateItem(Article a, bool creating) =>
        Article.Categories.Contains(a.Category) && Guide.Articles().Any(x => x.Image == a.Image)
            ? null : "Выберите раздел и иллюстрацию из списка.";
}
