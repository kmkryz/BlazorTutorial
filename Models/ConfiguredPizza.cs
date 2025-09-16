using System.Globalization;

namespace BlazorTutorial.Models;

public class ConfiguredPizza
{
    public int Id { get; set; }
    public PizzaSpecial Special { get; set; } = new();
    public int Size { get; set; } = 12;
    public List<Topping> Toppings { get; set; } = new();

    public decimal GetTotalPrice()
    {
        return Special.BasePrice + Toppings.Sum(t => t.Price);
    }

    public string GetFormattedTotalPrice() => GetTotalPrice().ToString("C", CultureInfo.CreateSpecificCulture("en-US"));

    public string GetFormattedSize() => Size switch
    {
        8 => "Small (8\")",
        10 => "Medium (10\")",
        12 => "Large (12\")",
        14 => "Extra Large (14\")",
        _ => $"{Size}\""
    };
}
