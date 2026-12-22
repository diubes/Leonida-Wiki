using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class LinesController(AppDbContext db) : CrudController<OrderLine>(db, "Позиции заказов")
{
    protected override IQueryable<OrderLine> Rows => Db.Lines.Include(l => l.Product);
    protected override AdminRow Summary(OrderLine l) =>
        new(l.Id, l.Product!.Name, $"Заказ №{l.OrderId} · {l.Quantity} шт.", Basket.Money(l.Subtotal),
            l.Product.Image, $"/manage/orders/{l.OrderId}");

    protected override void PrepareForm(OrderLine item)
    {
        ViewBag.Orders = Db.Orders.OrderByDescending(o => o.Id).ToList();
        ViewBag.Products = Db.Products.OrderBy(p => p.Name).ToList();
    }

    protected override string? ValidateItem(OrderLine l, bool creating) =>
        Db.Orders.Any(o => o.Id == l.OrderId) && Db.Products.Any(p => p.Id == l.ProductId)
            ? null : "Выберите существующие заказ и товар.";
}
