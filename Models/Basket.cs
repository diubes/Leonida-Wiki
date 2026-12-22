using System.Text.Json;

namespace WebApplication2.Models;

// Цены всегда загружаются из БД. Версия отличает текущую корзину от старых форм.
public static class Basket
{
    const string Key = "cart";
    public static Dictionary<int, int> Read(ISession session) =>
        JsonSerializer.Deserialize<Dictionary<int, int>>(session.GetString(Key) ?? "{}")!;

    public static string Revision(ISession session) => session.GetString("cart.version") ?? "";

    public static void Write(ISession session, Dictionary<int, int> items)
    {
        session.SetString(Key, JsonSerializer.Serialize(items));
        session.SetString("cart.version", Guid.NewGuid().ToString("N"));
    }

    public static string Snapshot(ISession session, List<OrderLine> lines) =>
        Revision(session) + ":" + string.Join(";", lines.OrderBy(l => l.ProductId)
            .Select(l => $"{l.ProductId}/{l.Quantity}/{l.UnitPrice}"));

    public static string Money(long value) =>
        value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
}
