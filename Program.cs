using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorTutorial;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Add services for the tutorial
builder.Services.AddScoped<BlazorTutorial.Services.DataService>();
builder.Services.AddScoped<BlazorTutorial.Services.CartService>();
builder.Services.AddScoped<BlazorTutorial.Services.PizzaService>();

await builder.Build().RunAsync();
