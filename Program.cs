using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using WebApplication2.Models;
using WebApplication2.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var demo = builder.Configuration.GetValue<bool>("PracticeDemo");
bool setupOwner = builder.Configuration.GetValue<bool>("SetupOwner");
if (setupOwner && demo)
{
    Console.WriteLine("Выберите либо постоянную настройку, либо временный показ.");
    Environment.ExitCode = 1;
    return;
}
if (demo && !DemoSession.Confirm())
{
    Console.WriteLine("Неверный код показа.");
    Environment.ExitCode = 1;
    return;
}
using var temporary = demo ? DemoSession.Open() : null;
if (temporary != null)
    builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(temporary.ConnectionString));
else
{
    var data = Directory.CreateDirectory(builder.Configuration["LeonidaData"]
        ?? LocalLaunch.DataFolder(builder.Environment.ContentRootPath));
    string database = Path.Combine(data.FullName, "leonida.db");
    string backup = Path.Combine(data.FullName, OwnerSetup.BackupName);
    string catalog = Path.Combine(builder.Environment.ContentRootPath, "SQL", "catalog.db");
    try
    {
        if (File.Exists(backup) && (setupOwner || !File.Exists(database)))
        {
            OwnerSetup.Restore(backup, database);
            setupOwner = false;
        }
        else if (!File.Exists(database) && File.Exists(catalog))
        {
            File.Copy(catalog, database, overwrite: false);
        }
    }
    catch (Exception ex) when (ex is IOException or InvalidOperationException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"База не изменена. {ex.Message}");
        Environment.ExitCode = 1;
        return;
    }
    builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(
        new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
        { DataSource = database, ForeignKeys = true }.ToString()));
}

builder.Services.AddScoped<IPasswordHasher<Member>, PasswordHasher<Member>>();
builder.Services.AddScoped<AccountEvents>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = demo ? "Leonida.Demo.Auth" : "Leonida.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/denied";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = false;
    options.EventsType = typeof(AccountEvents);
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("registration", limit =>
    {
        limit.PermitLimit = 8;
        limit.Window = TimeSpan.FromMinutes(1);
    });
    options.AddFixedWindowLimiter("owner", limit =>
    {
        limit.PermitLimit = 5;
        limit.Window = TimeSpan.FromMinutes(1);
        limit.QueueLimit = 0;
    });
    options.OnRejected = async (rejection, token) =>
    {
        var response = rejection.HttpContext.Response;
        response.ContentType = "text/plain; charset=utf-8";
        response.Headers.RetryAfter = "60";
        await response.WriteAsync("Слишком много попыток. Вернитесь в профиль и повторите через минуту.", token);
    };
});
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.Cookie.Name = demo ? "Leonida.Demo.Cart" : "Leonida.Cart";
    o.IdleTimeout = TimeSpan.FromHours(2);
    o.Cookie.IsEssential = true;
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Initialize();
    if (setupOwner)
    {
        try
        {
            OwnerSetup.Create(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher<Member>>());
        }
        catch (Exception ex) when (ex is InvalidOperationException or DbUpdateException or Microsoft.Data.Sqlite.SqliteException)
        {
            Console.Error.WriteLine(ex is InvalidOperationException ? ex.Message : "Не удалось записать владельца. Закройте другие копии сайта.");
            Environment.ExitCode = 1;
            return;
        }
    }
    if (demo) DemoSession.AddPresenter(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher<Member>>());
    if (app.Configuration.GetValue<bool>("CheckDatabase"))
    {
        Console.WriteLine($"Leonida Wiki: {db.Model.GetEntityTypes().Count()} tables, " +
            $"{db.Articles.Count()} articles, {db.Products.Count()} products, {db.ProductCategories.Count()} category links.");
        return;
    }
}
if (app.Configuration.GetValue<bool>("OpenBrowser")) LocalLaunch.OpenWhenReady(app);
app.UseExceptionHandler("/status/500");
app.UseStatusCodePagesWithReExecute("/status/{0}");
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapControllerRoute("Product", "shop/{id:int:min(1)}", new { controller = "Store", action = "Details" });
app.MapControllerRoute("legacy", "Home/Index", new { controller = "Home", action = "Legacy" });
app.Run();
