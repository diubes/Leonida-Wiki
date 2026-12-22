using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class AccountForm
{
    [StringLength(40)] public string? Name { get; set; }
    [Required, EmailAddress(ErrorMessage = "Введите корректную почту."), StringLength(120)]
    public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Введите от 8 до 100 символов пароля.")]
    public string Password { get; set; } = "";
    public bool Remember { get; set; }
    public string? ReturnUrl { get; set; }
}
