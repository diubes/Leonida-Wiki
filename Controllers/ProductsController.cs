using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class ProductsController(AppDbContext db) : CrudController<Product>(db, "Товары")
{
    protected override string Summary(Product p) => $"{p.Name} · {p.Category} · {Basket.Money(p.Price)}";
    protected override string? ValidateItem(Product p, bool creating) =>
        Product.Categories.Contains(p.Category) && Product.Pictures.ContainsKey(p.Image)
            ? null : "Выберите категорию и фото из списка.";
    protected override string? PreventDelete(Product p) => Db.Lines.Any(l => l.ProductId == p.Id)
        ? "Товар есть в заказах. Сначала удалите связанные позиции." : null;
}
