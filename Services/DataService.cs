using BlazorTutorial.Models;

namespace BlazorTutorial.Services;

public class DataService
{
    private readonly List<Product> _products;
    private readonly List<User> _users;

    public DataService()
    {
        _products = new List<Product>
        {
            new Product { Id = 1, Name = "Margherita Pizza", Description = "Classic tomato sauce, fresh mozzarella, and basil", Price = 12.99M, Category = "Pizza", ImageUrl = "img/margherita.jpg" },
            new Product { Id = 2, Name = "Pepperoni Pizza", Description = "Spicy pepperoni with mozzarella cheese", Price = 14.99M, Category = "Pizza", ImageUrl = "img/pepperoni.jpg" },
            new Product { Id = 3, Name = "Supreme Pizza", Description = "Pepperoni, sausage, peppers, onions, and mushrooms", Price = 16.99M, Category = "Pizza", ImageUrl = "img/supreme.jpg" },
            new Product { Id = 4, Name = "BBQ Chicken Pizza", Description = "Grilled chicken, BBQ sauce, red onions, and cilantro", Price = 15.99M, Category = "Pizza", ImageUrl = "img/bbq-chicken.jpg" },
            new Product { Id = 5, Name = "Veggie Deluxe", Description = "Bell peppers, mushrooms, onions, olives, and tomatoes", Price = 13.99M, Category = "Pizza", ImageUrl = "img/veggie.jpg" },
            new Product { Id = 6, Name = "Garlic Bread", Description = "Fresh baked bread with garlic butter and herbs", Price = 4.99M, Category = "Sides", ImageUrl = "img/garlic-bread.jpg" },
            new Product { Id = 7, Name = "Caesar Salad", Description = "Fresh romaine lettuce, croutons, parmesan, and caesar dressing", Price = 7.99M, Category = "Salads", ImageUrl = "img/caesar-salad.jpg" },
            new Product { Id = 8, Name = "Chocolate Lava Cake", Description = "Warm chocolate cake with molten center and vanilla ice cream", Price = 6.99M, Category = "Desserts", ImageUrl = "img/lava-cake.jpg" }
        };

        _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john@example.com", JoinDate = new DateTime(2020, 1, 15) },
            new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", JoinDate = new DateTime(2020, 2, 20) },
            new User { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", JoinDate = new DateTime(2020, 3, 10) },
            new User { Id = 4, Name = "Alice Brown", Email = "alice@example.com", JoinDate = new DateTime(2020, 4, 5) },
            new User { Id = 5, Name = "Charlie Wilson", Email = "charlie@example.com", JoinDate = new DateTime(2020, 5, 12) }
        };
    }

    public List<Product> GetProducts() => _products.ToList();
    public Product? GetProduct(int id) => _products.FirstOrDefault(p => p.Id == id);
    public List<Product> GetProductsByCategory(string category) => _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<User> GetUsers() => _users.ToList();
    public User? GetUser(int id) => _users.FirstOrDefault(u => u.Id == id);
    public List<User> SearchUsers(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return _users.ToList();

        return _users.Where(u => 
            u.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }
}
