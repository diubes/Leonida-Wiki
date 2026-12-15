using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class MembersController(AppDbContext db, IPasswordHasher<Member> hasher)
    : CrudController<Member>(db, "Пользователи")
{
    private bool Self(Member m) => m.Id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier);
    protected override string Summary(Member m) =>
        $"{m.Name} · {m.Email} · {(m.IsAdmin ? "Администратор" : "Покупатель")}";

    protected override string? ValidateItem(Member m, bool creating)
    {
        m.Email = m.Email.Trim().ToLowerInvariant();
        if (m.IsAdmin && m.Email != Db.Entry(m).Property(x => x.Email).OriginalValue)
            return "Почта владельца закреплена за аккаунтом.";
        if (Db.Members.Any(x => x.Email == m.Email && x.Id != m.Id)) return "Эта почта уже занята.";
        if (creating && string.IsNullOrWhiteSpace(m.NewPassword)) return "Задайте пароль.";
        if (!string.IsNullOrWhiteSpace(m.NewPassword))
            m.PasswordHash = hasher.HashPassword(m, m.NewPassword);
        m.Stamp = Guid.NewGuid().ToString();
        return null;
    }

    protected override string? PreventDelete(Member m)
    {
        if (m.IsAdmin || Self(m)) return "Нельзя удалить собственную учётную запись.";
        return Db.Orders.Any(o => o.MemberId == m.Id) ? "Сначала удалите заказы пользователя." : null;
    }
}
