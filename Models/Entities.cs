using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApplication2.Models;

public abstract class Entity
{
    [BindNever] public int Id { get; set; }
}

public class Member : Entity
{
    [Required, StringLength(40)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
    [BindNever] public bool IsAdmin { get; private set; }
    [BindNever] public string PasswordHash { get; set; } = "";
    [BindNever] public string Stamp { get; set; } = Guid.NewGuid().ToString();
    [NotMapped, StringLength(100, MinimumLength = 8)] public string? NewPassword { get; set; }
}

public class Product : Entity
{
    [Required, StringLength(70)] public string Name { get; set; } = "";
    [Required, StringLength(500)] public string Description { get; set; } = "";
    [Required] public string Image { get; set; } = "";
    [BindNever, ValidateNever] public ProductCategory? Section { get; set; }

    // Форма редактирует название раздела, в базе оно хранится только в связи.
    [NotMapped]
    public string? Category
    {
        get => Section?.Category;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) Section = null;
            else (Section ??= new ProductCategory()).Category = value;
        }
    }
    [Range(1, 1000000)] public int Price { get; set; }
    public static readonly Dictionary<string,string> Pictures = new()
    {
        ["shirt"] = "Футболка", ["cap"] = "Кепка", ["tote"] = "Шопер",
        ["poster"] = "Постер", ["mug"] = "Кружка", ["pins"] = "Значки"
    };
    public static readonly string[] Categories = ["Одежда", "Аксессуары", "Для дома"];
}

public class Order : Entity
{
    public int MemberId { get; set; }
    [BindNever] public Member? Member { get; set; }
    [Required, StringLength(60)] public string Customer { get; set; } = "";
    [Required] public string Pickup { get; set; } = "Вайс-Сити";
    public static readonly string[] Points = ["Вайс-Сити", "Леонида-Кис", "Порт-Геллхорн"];
    [BindNever] public DateTime Created { get; set; } = DateTime.UtcNow;
    [Required] public string Status { get; set; } = "Новый";
    [BindNever] public List<OrderLine> Lines { get; set; } = [];
    public long Total => Lines.Sum(x => x.Subtotal);
    public static readonly string[] States = ["Новый", "В работе", "Завершён", "Отменён"];
}

public class OrderLine : Entity
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    [BindNever] public Product? Product { get; set; }
    [Range(1, 99)] public int Quantity { get; set; } = 1;
    [Range(1, 1000000)] public int UnitPrice { get; set; }
    public long Subtotal => (long)Quantity * UnitPrice;
}
