using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class OrdersController(AppDbContext db) : CrudController<Order>(db, "Заказы")
{
    protected override IQueryable<Order> Rows => Db.Orders.Include(o => o.Lines);
    protected override AdminRow Summary(Order o) =>
        new(o.Id, $"{o.Customer} · {o.Pickup}", o.Status, Basket.Money(o.Total),
            Link: $"/manage/lines?q={Uri.EscapeDataString($"Заказ №{o.Id} ·")}");
    protected override void PrepareForm(Order item) => ViewBag.Users = Db.Members.OrderBy(m => m.Email).ToList();
    protected override string? ValidateItem(Order o, bool creating) =>
        Order.States.Contains(o.Status) && Order.Points.Contains(o.Pickup) && Db.Members.Any(m => m.Id == o.MemberId)
            ? null : "Выберите пользователя и статус.";
}
