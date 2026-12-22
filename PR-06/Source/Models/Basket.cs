using System.Text.Json;

namespace WebApplication2.Models;

// В сессии остаются только идентификаторы и количество. Цены загружаются из БД.
public static class Basket
{
    const string Key = "cart";
    public static Dictionary<int, int> Read(ISession session) =>
        JsonSerializer.Deserialize<Dictionary<int, int>>(session.GetString(Key) ?? "{}")!;

    public static void Write(ISession session, Dictionary<int, int> items) =>
        session.SetString(Key, JsonSerializer.Serialize(items));

    public static string Money(long value) =>
        value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
}
