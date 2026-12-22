namespace WebApplication2.Models;

public record AdminRow(int Id, string Name, string Detail, string Value,
    string? Image = null, string? Link = null);

public record AdminSection(string Key, string Title, string Description, string[] Columns)
{
    public static readonly AdminSection[] All =
    [
        new("articles", "Статьи", "Тексты и иллюстрации энциклопедии", ["Название", "Раздел", "В оригинале"]),
        new("products", "Товары", "Карточки сувениров, фотографии и цены", ["Товар", "Раздел", "Цена"]),
        new("productcategories", "Разделы товаров", "Привязка товаров к разделам магазина", ["Товар", "Раздел", "ID товара"]),
        new("members", "Пользователи", "Учётные записи и смена пароля", ["Имя", "Почта", "Роль"]),
        new("orders", "Заказы", "Получатели, статусы и суммы заказов", ["Получатель", "Статус", "Итого"]),
        new("lines", "Позиции заказов", "Количество и стоимость каждой позиции", ["Товар", "Заказ", "Сумма"])
    ];
}
