using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class OrdersController(AppDbContext db) : CrudController<Order>(db, "Заказы")
{
    protected override IQueryable<Order> Rows => Db.Orders.Include(o => o.Lines).Include(o => o.Member);
    protected override string Summary(Order o) =>
        $"{o.Customer} · {o.Pickup} · {o.Member!.Email} · {o.Status} · {Basket.Money(o.Total)}";
    protected override void PrepareForm() => ViewBag.Users = Db.Members.OrderBy(m => m.Email).ToList();
    protected override string? ValidateItem(Order o, bool creating) =>
        Order.States.Contains(o.Status) && Order.Points.Contains(o.Pickup) && Db.Members.Any(m => m.Id == o.MemberId)
            ? null : "Выберите пользователя и статус.";
}
