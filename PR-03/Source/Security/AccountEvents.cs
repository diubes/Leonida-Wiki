using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;

namespace WebApplication2.Security;

public class AccountEvents(AppDbContext db) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var user = context.Principal!;
        bool validId = int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
        var stamp = user.FindFirstValue("stamp");
        var admin = user.IsInRole("Admin");
        if (validId && id > 0 && !string.IsNullOrEmpty(stamp) && await db.Members.AnyAsync(x => x.Id == id && x.Stamp == stamp && x.IsAdmin == admin))
            return;

        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
    }
}
