using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApplication2.Models;

// У товара может быть одна привязка или ни одной. Раздел выбирается из Product.Categories.
public class ProductCategory : Entity
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите товар из списка.")] public int ProductId { get; set; }
    [Required] public string Category { get; set; } = "";
    [BindNever, ValidateNever] public Product? Product { get; set; }
}
