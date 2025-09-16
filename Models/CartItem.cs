using System.Globalization;

namespace BlazorTutorial.Models;

public class CartItem
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; } = 1;
    
    public decimal TotalPrice => Product.Price * Quantity;
    public string GetFormattedTotalPrice() => TotalPrice.ToString("C", CultureInfo.CreateSpecificCulture("en-US"));
}
