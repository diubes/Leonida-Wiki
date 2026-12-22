using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;

namespace WebApplication2.Security;

// Этот код не расшифровывает личную копию. Он нужен только для первой
// настройки роли на локальном сайте, где ещё нет администратора.
internal static class OwnerAccess
{
    private const string Digest = "45CED761B647EA2660C191F306F795415C85718C380438B9A46A846CEA33F033";

    internal static bool Available(HttpContext context, AppDbContext db)
    {
        var address = context.Connection.RemoteIpAddress;
        if (address == null || !System.Net.IPAddress.IsLoopback(address)) return false;
        var settings = new SqliteConnectionStringBuilder(db.Database.GetConnectionString());
        return settings.Mode != SqliteOpenMode.Memory && !db.Members.Any(m => m.IsAdmin);
    }

    internal static bool Matches(string? input)
    {
        if (input is null || input.Length > 64) return false;
        var value = input.Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();
        return value.Length == 20 && CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(value)), Convert.FromHexString(Digest));
    }
}
