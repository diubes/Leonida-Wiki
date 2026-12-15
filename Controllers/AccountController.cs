using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class AccountController(AppDbContext db, IPasswordHasher<Member> hasher) : Controller
{
    [HttpGet("/login")]
    public IActionResult Login(string? returnUrl) => Form(new() { ReturnUrl = returnUrl }, false);

    [HttpGet("/register")]
    public IActionResult Register(string? returnUrl) => Form(new() { ReturnUrl = returnUrl }, true);

    private IActionResult Form(AccountForm input, bool registration)
    {
        ViewBag.Register = registration;
        ViewBag.Title = registration ? "Регистрация" : "Вход";
        return View("Form", input);
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register(AccountForm input)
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
        var user = new Member
        {
            Name = input.Name!.Trim(), Email = email
        };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        db.Members.Add(user);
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
            ModelState.AddModelError("", "Проверьте почту и пароль.");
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
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        ViewBag.Orders = db.Orders.Include(o => o.Lines).ThenInclude(l => l.Product)
            .Where(o => o.MemberId == id).OrderByDescending(o => o.Id).ToList();
        return View(db.Members.Find(id));
    }

    [HttpGet("/denied")]
    public IActionResult Denied()
    {
        Response.StatusCode = 403;
        ViewBag.Title = "Доступ ограничен";
        return View();
    }
}

