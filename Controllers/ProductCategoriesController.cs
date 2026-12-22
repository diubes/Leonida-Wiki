using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class ProductCategoriesController(AppDbContext db)
    : CrudController<ProductCategory>(db, "Разделы товаров")
{
    protected override IQueryable<ProductCategory> Rows => Db.ProductCategories.Include(s => s.Product);
    protected override AdminRow Summary(ProductCategory s) =>
        new(s.Id, s.Product!.Name, s.Category, $"#{s.ProductId}", s.Product.Image, $"/shop/{s.ProductId}");

    protected override void PrepareForm(ProductCategory item) =>
        ViewBag.Products = Db.Products.Where(p => p.Section == null || p.Section.Id == item.Id)
            .OrderBy(p => p.Name).ToList();

    protected override string? ValidateItem(ProductCategory item, bool creating)
    {
        if (!Product.Categories.Contains(item.Category) || !Db.Products.Any(p => p.Id == item.ProductId))
            return "Выберите товар и раздел из списка.";
        if (Db.ProductCategories.Any(s => s.ProductId == item.ProductId && s.Id != item.Id))
            return "Товар уже входит в раздел. Измените существующую привязку.";
        return null;
    }
}
