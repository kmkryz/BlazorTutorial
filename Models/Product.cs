using System.Globalization;

namespace BlazorTutorial.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    
    public string GetFormattedPrice() => Price.ToString("C", CultureInfo.CreateSpecificCulture("en-US"));
    public string GetFormattedPriceNoSymbol() => Price.ToString("F2", CultureInfo.CreateSpecificCulture("en-US"));
}
