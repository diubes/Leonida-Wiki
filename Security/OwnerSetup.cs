using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Security;

// Консольная настройка до запуска HTTP-сервера. Ни регистрация, ни форма
// редактирования покупателя не могут назначить роль владельца.
internal static class OwnerSetup
{
    private const string KeyDigest = "1D42301762DE8970A53EE5A2D974ABA91E6EB9FFE040573439FE38B55CE149FA";
    internal const string BackupName = "owner.lwb";

    private static string ReadHidden(string prompt)
    {
        Console.Write(prompt + " ");
        if (Console.IsInputRedirected) return Console.ReadLine() ?? "";
        var text = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Escape) { text.Clear(); break; }
            if (key.Key == ConsoleKey.Backspace && text.Length > 0)
            {
                text.Length--;
                Console.Write("\b \b");
            }
            if (!char.IsControl(key.KeyChar) && text.Length < 150)
            {
                text.Append(key.KeyChar);
                Console.Write('*');
            }
        }
        Console.WriteLine();
        return text.ToString();
    }

    private static byte[] CheckKey()
    {
        var code = ReadHidden("Личный код настройки (32 знака, не пароль от сайта):")
            .Replace(" ", "").Replace("-", "").Trim();
        if (code.Length == 32 && code.All(char.IsAsciiHexDigit))
        {
            var key = Convert.FromHexString(code);
            if (CryptographicOperations.FixedTimeEquals(SHA256.HashData(key), Convert.FromHexString(KeyDigest)))
                return key;
            CryptographicOperations.ZeroMemory(key);
        }
        throw new InvalidOperationException("Неверный код настройки. Код временного показа сюда не подходит.");
    }

    // В личной поставке лежит только зашифрованный снимок SQLite.
    // Сначала проверяем подлинность содержимого, затем создаём новый файл.
    public static void Restore(string backup, string target)
    {
        if (File.Exists(target))
            throw new InvalidOperationException("Здесь уже есть база. Для переноса распакуйте архив в новую папку.");
        var payload = File.ReadAllBytes(backup);
        if (payload.Length < 44 || !payload.AsSpan(0,4).SequenceEqual("LW01"u8))
            throw new InvalidOperationException("Неверный формат резервной копии.");
        var key = CheckKey();
        var plain = new byte[payload.Length - 32];
        var temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using var aes = new AesGcm(key, 16);
            aes.Decrypt(payload.AsSpan(4, 12), payload.AsSpan(16, plain.Length),
                payload.AsSpan(payload.Length - 16), plain, "LW01"u8);
            if (!plain.AsSpan(0,16).SequenceEqual("SQLite format 3\0"u8))
                throw new InvalidOperationException("В копии нет базы SQLite.");
            File.WriteAllBytes(temp, plain);
            File.Move(temp, target, overwrite: false);
            Console.WriteLine("База перенесена. Войдите с почтой и паролем домашнего сайта.");
        }
        catch (CryptographicException)
        {
            throw new InvalidOperationException("Не удалось проверить резервную копию. Скачайте личный архив заново.");
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(plain);
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    public static void Create(AppDbContext db, IPasswordHasher<Member> hasher)
    {
        if (db.Members.Any(m => m.IsAdmin))
            throw new InvalidOperationException("Владелец уже настроен. Откройте Start-Leonida.cmd для входа.");

        CryptographicOperations.ZeroMemory(CheckKey());
        Console.Write("Почта владельца: ");
        string email = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        if (email.Length > 120 || !new EmailAddressAttribute().IsValid(email))
            throw new InvalidOperationException("Проверьте адрес почты.");

        var buyer = db.Members.AsNoTracking().SingleOrDefault(m => m.Email == email);
        if (buyer != null)
        {
            string previous = ReadHidden("Эта почта уже занята. Введите текущий пароль покупателя:");
            if (hasher.VerifyHashedPassword(buyer, buyer.PasswordHash, previous) == PasswordVerificationResult.Failed)
                throw new InvalidOperationException("Пароль не подошёл. Учётная запись не изменена.");
        }
        string password = ReadHidden("Новый пароль сайта (8–100 символов):");
        if (password.Length is < 8 or > 100 || string.IsNullOrWhiteSpace(password)
            || password != ReadHidden("Повторите новый пароль:"))
            throw new InvalidOperationException("Проверьте длину и совпадение паролей.");
        if (buyer != null && hasher.VerifyHashedPassword(buyer, buyer.PasswordHash, password) != PasswordVerificationResult.Failed)
            throw new InvalidOperationException("Для владельца нужен новый пароль, отличный от пароля покупателя.");

        // Не держим транзакцию открытой, пока человек вводит данные.
        using var tx = db.Database.BeginTransaction();
        var member = db.Members.SingleOrDefault(m => m.Email == email);
        if (db.Members.Any(m => m.IsAdmin) || member?.Id != buyer?.Id || member?.Stamp != buyer?.Stamp)
            throw new InvalidOperationException("Состав пользователей изменился. Повторите настройку.");
        if (member == null)
        {
            member = new Member { Name = "Владелец", Email = email };
            db.Members.Add(member);
        }
        member.PasswordHash = hasher.HashPassword(member, password);
        member.Stamp = Guid.NewGuid().ToString();
        db.Entry(member).Property(m => m.IsAdmin).CurrentValue = true;
        db.SaveChanges();
        tx.Commit();
        Console.WriteLine("Владелец настроен. Войдите на сайт с указанной почтой и новым паролем.");
    }
}
