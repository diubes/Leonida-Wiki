using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class CheckoutForm
{
    [Required(ErrorMessage = "Укажи имя получателя."), StringLength(60, ErrorMessage = "Имя не длиннее 60 символов.")]
    public string Customer { get; set; } = "";
    public string Pickup { get; set; } = Order.Points[0];
    public long Total { get; set; }
    public string Snapshot { get; set; } = "";
    [BindNever] public List<OrderLine> Lines { get; set; } = [];
}
