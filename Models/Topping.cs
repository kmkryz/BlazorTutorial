using System.Globalization;

namespace BlazorTutorial.Models;

public class Topping
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public string GetFormattedPrice() => Price.ToString("C", CultureInfo.CreateSpecificCulture("en-US"));
}
