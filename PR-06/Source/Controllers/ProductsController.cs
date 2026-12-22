using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class ProductsController(AppDbContext db) : CrudController<Product>(db, "Товары")
{
    protected override IQueryable<Product> Rows => Db.Products.Include(p => p.Section);
    protected override AdminRow Summary(Product p) =>
        new(p.Id, p.Name, p.Category ?? "Без раздела", Basket.Money(p.Price), p.Image, $"/shop/{p.Id}");
    protected override string? ValidateItem(Product p, bool creating) =>
        (p.Category == null || Product.Categories.Contains(p.Category)) && Product.Pictures.ContainsKey(p.Image)
            ? null : "Выберите раздел и фото из списка.";
    protected override string? PreventDelete(Product p) => Db.Lines.Any(l => l.ProductId == p.Id)
        ? "Товар есть в заказах. Сначала удалите связанные позиции." : null;
}
