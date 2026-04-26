using System.Text.Json.Serialization;

namespace ClientApp.Models;
// Copilot generated the Product class based on the JSON response from the API
public class Product
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("price")]
    public double Price { get; set; }
    [JsonPropertyName("stock")]
    public int Stock { get; set; }
}