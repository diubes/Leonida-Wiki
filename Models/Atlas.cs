namespace WebApplication2.Models;
public record Pin(Article Article, int X, int Y);
public record Atlas(List<Pin> Pins, Pin? Selected);
