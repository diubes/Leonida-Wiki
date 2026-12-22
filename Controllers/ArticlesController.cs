using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class ArticlesController(AppDbContext db) : CrudController<Article>(db, "Статьи")
{
    protected override AdminRow Summary(Article a) =>
        new(a.Id, a.Title, a.Category, a.Original, a.Image, $"/wiki/{a.Id}");
    protected override string? ValidateItem(Article a, bool creating) =>
        Article.Categories.Contains(a.Category) && Guide.Articles().Any(x => x.Image == a.Image)
            ? null : "Выберите раздел и иллюстрацию из списка.";
}
