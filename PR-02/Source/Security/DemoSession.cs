using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Security;

// На чужом компьютере можно показать CRUD без копирования домашней базы.
// Режим включается только до запуска сервера. Веб-формы не выдают роль Admin.
internal static class DemoSession
{
    private const string InviteHash = "FE90DC9F4426F6BBC68D54BD7B5BD00186BAD4A570BC988DB7CF010CEC96F314";

    public static bool Confirm()
    {
        Console.Write("Код временного показа (20 знаков, ввод скрыт): ");
        var code = new StringBuilder();
        if (Console.IsInputRedirected)
            code.Append(Console.ReadLine());
        else
        {
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace && code.Length > 0) code.Length--;
                if (char.IsAsciiHexDigit(key.KeyChar)) code.Append(key.KeyChar);
            }
        }
        Console.WriteLine();
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(code.ToString().Trim().ToUpperInvariant()));
        return CryptographicOperations.FixedTimeEquals(digest, Convert.FromHexString(InviteHash));
    }

    public static SqliteConnection Open()
    {
        // Отдельное подключение держит SQLite в памяти до остановки сервера.
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Guid.NewGuid().ToString("N"), Mode = SqliteOpenMode.Memory,
            Cache = SqliteCacheMode.Shared, ForeignKeys = true, Pooling = false
        }.ToString());
        connection.Open();
        return connection;
    }

    public static void AddPresenter(AppDbContext db, IPasswordHasher<Member> hasher)
    {
        var settings = new SqliteConnectionStringBuilder(db.Database.GetConnectionString());
        if (settings.Mode != SqliteOpenMode.Memory || db.Members.Any())
            throw new InvalidOperationException("Для показа нужна пустая временная база.");

        var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        var member = new Member { Name = "Редактор", Email = "demo@example.org" };
        member.PasswordHash = hasher.HashPassword(member, password);
        db.Members.Add(member);
        db.Entry(member).Property(m => m.IsAdmin).CurrentValue = true;
        db.SaveChanges();
        Console.WriteLine($"Временный вход: {member.Email}    Пароль: {password}");
        Console.WriteLine("Данные показа исчезнут после остановки сервера.");
    }
}
