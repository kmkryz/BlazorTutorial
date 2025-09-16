using BlazorTutorial.Models;

namespace BlazorTutorial.Services;

public class PizzaService
{
    private List<PizzaSpecial> _specials = new();
    private List<Topping> _toppings = new();

    public PizzaService()
    {
        InitializeData();
    }

    private void InitializeData()
    {
        _specials = new List<PizzaSpecial>
        {
            new PizzaSpecial { Id = 1, Name = "Basic Cheese Pizza", BasePrice = 9.99m, Description = "It's cheesy and delicious. Why wouldn't you want one?", ImageUrl = "img/pizzas/cheese.jpg" },
            new PizzaSpecial { Id = 2, Name = "The Baconatorizor", BasePrice = 11.99m, Description = "It has EVERY kind of bacon", ImageUrl = "img/pizzas/bacon.jpg" },
            new PizzaSpecial { Id = 3, Name = "Classic pepperoni", BasePrice = 10.50m, Description = "It's the pizza you grew up with, but Blazing hot!", ImageUrl = "img/pizzas/pepperoni.jpg" },
            new PizzaSpecial { Id = 4, Name = "Buffalo chicken", BasePrice = 12.75m, Description = "Spicy chicken, hot sauce, and bleu cheese, guaranteed to warm you up", ImageUrl = "img/pizzas/buffalo-chicken.jpg" },
            new PizzaSpecial { Id = 5, Name = "Mushroom Lovers", BasePrice = 11.00m, Description = "It has mushrooms. Isn't that obvious?", ImageUrl = "img/pizzas/mushroom.jpg" },
            new PizzaSpecial { Id = 6, Name = "The Brit", BasePrice = 10.25m, Description = "When in London...", ImageUrl = "img/pizzas/brit.jpg" },
            new PizzaSpecial { Id = 7, Name = "Veggie Delight", BasePrice = 11.50m, Description = "It's like salad, but on a pizza", ImageUrl = "img/pizzas/salad.jpg" },
            new PizzaSpecial { Id = 8, Name = "Margherita", BasePrice = 9.99m, Description = "Traditional Italian pizza with tomatoes and basil", ImageUrl = "img/pizzas/margherita.jpg" }
        };

        _toppings = new List<Topping>
        {
            new Topping { Id = 1, Name = "Extra cheese", Price = 2.50m },
            new Topping { Id = 2, Name = "American bacon", Price = 2.99m },
            new Topping { Id = 3, Name = "British bacon", Price = 2.99m },
            new Topping { Id = 4, Name = "Canadian bacon", Price = 2.99m },
            new Topping { Id = 5, Name = "Tea and crumpets", Price = 5.00m },
            new Topping { Id = 6, Name = "Fresh basil", Price = 1.00m },
            new Topping { Id = 7, Name = "Steak (medium-rare)", Price = 8.50m },
            new Topping { Id = 8, Name = "Blazing hot peppers", Price = 4.20m },
            new Topping { Id = 9, Name = "Crust", Price = 0.00m },
            new Topping { Id = 10, Name = "Beef sausages", Price = 3.00m },
            new Topping { Id = 11, Name = "Italian sausages", Price = 3.00m },
            new Topping { Id = 12, Name = "Mushrooms", Price = 1.50m },
            new Topping { Id = 13, Name = "Jalapeño peppers", Price = 1.00m },
            new Topping { Id = 14, Name = "Green peppers", Price = 1.00m },
            new Topping { Id = 15, Name = "Sun-dried tomatoes", Price = 3.25m },
            new Topping { Id = 16, Name = "Fresh basil", Price = 1.00m },
            new Topping { Id = 17, Name = "Spicy pepperoni", Price = 1.00m },
            new Topping { Id = 18, Name = "Bleu cheese", Price = 2.25m }
        };
    }

    public List<PizzaSpecial> GetPizzaSpecials() => _specials;
    public List<Topping> GetToppings() => _toppings;
    public PizzaSpecial? GetPizzaSpecial(int id) => _specials.FirstOrDefault(s => s.Id == id);
    public Topping? GetTopping(int id) => _toppings.FirstOrDefault(t => t.Id == id);
}
