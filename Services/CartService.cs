using BlazorTutorial.Models;
using System.Globalization;

namespace BlazorTutorial.Services;

public class CartService
{
    private readonly List<CartItem> _cartItems = new();

    public event Action? OnCartChanged;

    public List<CartItem> GetCartItems() => _cartItems.ToList();

    public void AddToCart(Product product, int quantity = 1)
    {
        var existingItem = _cartItems.FirstOrDefault(item => item.Product.Id == product.Id);
        
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            _cartItems.Add(new CartItem { Product = product, Quantity = quantity });
        }
        
        OnCartChanged?.Invoke();
    }

    public void RemoveFromCart(int productId)
    {
        var item = _cartItems.FirstOrDefault(item => item.Product.Id == productId);
        if (item != null)
        {
            _cartItems.Remove(item);
            OnCartChanged?.Invoke();
        }
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var item = _cartItems.FirstOrDefault(item => item.Product.Id == productId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                _cartItems.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }
            OnCartChanged?.Invoke();
        }
    }

    public void ClearCart()
    {
        _cartItems.Clear();
        OnCartChanged?.Invoke();
    }

    public int GetTotalItems() => _cartItems.Sum(item => item.Quantity);
    public decimal GetTotalPrice() => _cartItems.Sum(item => item.TotalPrice);
    public string GetFormattedTotalPrice() => GetTotalPrice().ToString("C", CultureInfo.CreateSpecificCulture("en-US"));
}
