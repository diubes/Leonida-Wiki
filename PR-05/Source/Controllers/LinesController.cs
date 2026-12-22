using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class LinesController(AppDbContext db) : CrudController<OrderLine>(db, "Позиции заказов")
{
    protected override IQueryable<OrderLine> Rows => Db.Lines.Include(l => l.Product);
    protected override string Summary(OrderLine l) =>
        $"Заказ №{l.OrderId} · {l.Product!.Name} × {l.Quantity} · {Basket.Money(l.Subtotal)}";

    protected override void PrepareForm()
    {
        ViewBag.Orders = Db.Orders.OrderByDescending(o => o.Id).ToList();
        ViewBag.Products = Db.Products.OrderBy(p => p.Name).ToList();
    }

    protected override string? ValidateItem(OrderLine l, bool creating) =>
        Db.Orders.Any(o => o.Id == l.OrderId) && Db.Products.Any(p => p.Id == l.ProductId)
            ? null : "Выберите существующие заказ и товар.";
}
