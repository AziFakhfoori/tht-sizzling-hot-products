using System.Text.Json;
namespace TheSizzlingHotProducts.IO;

public static class DataLoader
{
    public static IEnumerable<Product>? LoadProducts(string filePath)
    {
        return LoadListFromJson<Product>(filePath, "products");
    }

    public static IEnumerable<Order>? LoadOrders(string filePath)
    {
        return LoadListFromJson<Order>(filePath, "orders");
    }

    private static List<T>? LoadListFromJson<T>(string filePath, string itemName)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return null;
        }

        try
        {
            var jsonData = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<T>>(jsonData, JsonOptions);
            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading {itemName}: {ex.Message}");
            return null;
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

}