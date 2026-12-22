using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class Article
{
    public int Id { get; set; }
    [Required, StringLength(70)] public string Title { get; set; } = "";
    [Required, StringLength(70)] public string Original { get; set; } = "";
    [Required] public string Category { get; set; } = "";
    [Required] public string Image { get; set; } = "";
    [Required, StringLength(210)] public string Intro { get; set; } = "";
    [Required, StringLength(6000)] public string Body { get; set; } = "";
    public static readonly string[] Categories = ["Персонажи", "Локации", "Транспорт"];
}
