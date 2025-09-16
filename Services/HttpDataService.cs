using System.Net.Http.Json;
using BlazorTutorial.Models;

namespace BlazorTutorial.Services;

public class HttpDataService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpDataService> _logger;

    public HttpDataService(HttpClient httpClient, ILogger<HttpDataService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        try
        {
            _logger.LogInformation("Fetching products from API...");
            
            // Simulate API call with delay
            await Task.Delay(1000);
            
            // For demo purposes, return mock data
            // In a real app, this would be: return await _httpClient.GetFromJsonAsync<List<Product>>("api/products");
            return new List<Product>
            {
                new Product { Id = 1, Name = "Gaming Laptop", Description = "High-performance gaming laptop with RTX 4080", Price = 1999.99M, Category = "Electronics", ImageUrl = "img/laptop.jpg" },
                new Product { Id = 2, Name = "Wireless Headphones", Description = "Noise-cancelling wireless headphones", Price = 299.99M, Category = "Electronics", ImageUrl = "img/headphones.jpg" },
                new Product { Id = 3, Name = "Programming Book", Description = "Complete guide to C# and .NET development", Price = 49.99M, Category = "Books", ImageUrl = "img/book.jpg" },
                new Product { Id = 4, Name = "Office Chair", Description = "Ergonomic office chair with lumbar support", Price = 399.99M, Category = "Furniture", ImageUrl = "img/chair.jpg" },
                new Product { Id = 5, Name = "Smartphone", Description = "Latest smartphone with advanced camera", Price = 899.99M, Category = "Electronics", ImageUrl = "img/phone.jpg" },
                new Product { Id = 6, Name = "Coffee Maker", Description = "Programmable coffee maker with timer", Price = 129.99M, Category = "Appliances", ImageUrl = "img/coffee.jpg" }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching products from API");
            throw;
        }
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        try
        {
            _logger.LogInformation("Fetching product {ProductId} from API...", id);
            
            // Simulate API call with delay
            await Task.Delay(500);
            
            var products = await GetProductsAsync();
            return products.FirstOrDefault(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching product {ProductId} from API", id);
            throw;
        }
    }

    public async Task<List<User>> GetUsersAsync()
    {
        try
        {
            _logger.LogInformation("Fetching users from API...");
            
            // Simulate API call with delay
            await Task.Delay(800);
            
            return new List<User>
            {
                new User { Id = 1, Name = "John Doe", Email = "john@example.com", JoinDate = new DateTime(2020, 1, 15) },
                new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", JoinDate = new DateTime(2020, 2, 20) },
                new User { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", JoinDate = new DateTime(2020, 3, 10) },
                new User { Id = 4, Name = "Alice Brown", Email = "alice@example.com", JoinDate = new DateTime(2020, 4, 5) },
                new User { Id = 5, Name = "Charlie Wilson", Email = "charlie@example.com", JoinDate = new DateTime(2020, 5, 12) }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching users from API");
            throw;
        }
    }

    public async Task<User?> GetUserAsync(int id)
    {
        try
        {
            _logger.LogInformation("Fetching user {UserId} from API...", id);
            
            await Task.Delay(300);
            
            var users = await GetUsersAsync();
            return users.FirstOrDefault(u => u.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user {UserId} from API", id);
            throw;
        }
    }

    public async Task<bool> SaveProductAsync(Product product)
    {
        try
        {
            _logger.LogInformation("Saving product {ProductName} to API...", product.Name);
            
            // Simulate API call with delay
            await Task.Delay(1000);
            
            // In a real app, this would be:
            // var response = await _httpClient.PostAsJsonAsync("api/products", product);
            // return response.IsSuccessStatusCode;
            
            return true; // Simulate successful save
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving product {ProductName} to API", product.Name);
            return false;
        }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        try
        {
            _logger.LogInformation("Deleting product {ProductId} from API...", id);
            
            await Task.Delay(500);
            
            // In a real app, this would be:
            // var response = await _httpClient.DeleteAsync($"api/products/{id}");
            // return response.IsSuccessStatusCode;
            
            return true; // Simulate successful deletion
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product {ProductId} from API", id);
            return false;
        }
    }
}
