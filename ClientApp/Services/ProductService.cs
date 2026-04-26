using ClientApp.Models;
using System.Net.Http; // Copilot found the missing libary Add this line
using System.Text.Json;


public class ProductService
{
    private readonly HttpClient _http;
    public Product[]? Products { get; private set; }

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Product[]> GetProductsAsync()
    {
        // Only fetch if we don't already have the dataset
        if (Products != null) return Products;

        try {
            var response = await _http.GetAsync("http://localhost:5143/api/productlist");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            Products = JsonSerializer.Deserialize<Product[]>(json);
        }
        catch (Exception ex) {
            Console.WriteLine($"Error: {ex.Message}");
        }
        return Products;
    }
}