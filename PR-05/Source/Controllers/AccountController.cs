using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Security;
using Microsoft.AspNetCore.RateLimiting;

namespace WebApplication2.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AccountController(AppDbContext db, IPasswordHasher<Member> hasher) : Controller
{
    [HttpGet("/login")]
    public IActionResult Login(string? returnUrl) => Form(new() { ReturnUrl = returnUrl }, false);

    [HttpGet("/register")]
    public IActionResult Register(string? returnUrl) => Form(new() { ReturnUrl = returnUrl }, true);

    private IActionResult Form(AccountForm input, bool registration)
    {
        ViewBag.Register = registration;
        ViewBag.ShowMasterPassword = registration && OwnerAccess.Available(HttpContext, db);
        ViewBag.Title = registration ? "Регистрация" : "Вход";
        return View("Form", input);
    }

    [HttpPost("/register"), EnableRateLimiting("registration")]
    public async Task<IActionResult> Register(AccountForm input, [FromForm] string? masterPassword)
    {
        if (string.IsNullOrWhiteSpace(input.Name)) ModelState.AddModelError("Name", "Укажите имя.");
        if (!ModelState.IsValid) return Form(input, true);
        using var transaction = db.Database.BeginTransaction();
        var email = input.Email.Trim().ToLowerInvariant();
        if (db.Members.Any(x => x.Email == email))
        {
            ModelState.AddModelError("Email", "Эта почта уже зарегистрирована.");
            return Form(input, true);
        }
        // Проверка и запись выполняются в одной транзакции.
        bool requestAdmin = !string.IsNullOrWhiteSpace(masterPassword);
        if (requestAdmin && (!OwnerAccess.Available(HttpContext, db) || !OwnerAccess.Matches(masterPassword)))
        {
            ModelState.AddModelError("", "Мастер-пароль неверен или владелец уже назначен. Аккаунт не создан.");
            return Form(input, true);
        }
        var user = new Member
        {
            Name = input.Name!.Trim(), Email = email
        };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        db.Members.Add(user);
        if (requestAdmin)
        {
            db.Entry(user).Property(x => x.IsAdmin).CurrentValue = true;
            input.ReturnUrl = "/manage";
        }
        db.SaveChanges();
        transaction.Commit();
        return await Enter(user, input);
    }

    [HttpPost("/login")]
    public async Task<IActionResult> Login(AccountForm input)
    {
        if (!ModelState.IsValid) return Form(input, false);
        var email = input.Email.Trim().ToLowerInvariant();
        var user = db.Members.SingleOrDefault(x => x.Email == email);
        if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password)
            == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Проверьте почту и пароль. Аккаунт должен существовать в этой копии сайта.");
            return Form(input, false);
        }
        return await Enter(user, input);
    }

    private async Task<IActionResult> Enter(Member user, AccountForm input)
    {
        var identity = new ClaimsIdentity(new Claim[] {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.IsAdmin ? "Admin" : "Customer"),
            new("stamp", user.Stamp)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = input.Remember });
        return LocalRedirect(Url.IsLocalUrl(input.ReturnUrl) ? input.ReturnUrl : "/profile");
    }

    [Authorize, HttpPost("/logout")]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync();
        return Redirect("/");
    }

    [Authorize, HttpGet("/profile")]
    public IActionResult Profile()
    {
        ViewBag.Title = "Мой профиль";
        ViewBag.CanClaim = OwnerAccess.Available(HttpContext, db);
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        ViewBag.Orders = db.Orders.Include(o => o.Lines).ThenInclude(l => l.Product)
            .Where(o => o.MemberId == id).OrderByDescending(o => o.Id).ToList();
        return View(db.Members.Find(id));
    }

    [Authorize, HttpGet("/profile/owner")]
    public IActionResult Owner()
    {
        if (!OwnerAccess.Available(HttpContext, db)) return Forbid();
        ViewBag.Title = "Настройка владельца";
        return View();
    }

    [Authorize, HttpPost("/profile/owner"), EnableRateLimiting("owner")]
    public async Task<IActionResult> Owner([FromForm] string? currentPassword, [FromForm] string? masterPassword)
    {
        if (!OwnerAccess.Available(HttpContext, db)) return Forbid();
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var member = db.Members.Find(id);
        if (member == null || member.Stamp != User.FindFirstValue("stamp")) return Forbid();
        if (string.IsNullOrEmpty(currentPassword) || currentPassword.Length > 100 ||
            hasher.VerifyHashedPassword(member, member.PasswordHash, currentPassword) == PasswordVerificationResult.Failed
            || !OwnerAccess.Matches(masterPassword))
        {
            ViewBag.Title = "Настройка владельца";
            ModelState.AddModelError("", "Проверьте пароль аккаунта и мастер-пароль. Права не изменены.");
            return View();
        }

        // Из формы не принимаем идентификатор участника или роль. После проверки
        // повторно сверяем состояние в транзакции и отзываем все старые cookie.
        using (var tx = db.Database.BeginTransaction())
        {
            if (db.Members.Any(m => m.IsAdmin) ||
                !db.Members.Any(m => m.Id == id && m.Stamp == member.Stamp)) return Forbid();
            db.Entry(member).Property(m => m.IsAdmin).CurrentValue = true;
            member.Stamp = Guid.NewGuid().ToString();
            db.SaveChanges();
            tx.Commit();
        }
        TempData["Message"] = "Права администратора получены. Панель доступна в профиле.";
        return await Enter(member, new AccountForm());
    }

    [HttpGet("/denied")]
    public IActionResult Denied()
    {
        Response.StatusCode = 403;
        ViewBag.Title = "Доступ ограничен";
        return View();
    }
}
