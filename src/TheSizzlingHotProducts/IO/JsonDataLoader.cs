using System.Text.Json;
namespace TheSizzlingHotProducts.IO;

public  class JsonDataLoader : IDataLoader
{
    private const string ProductsItemName = "products";
    private const string OrdersItemName = "orders";
    public  IEnumerable<Product>? LoadProducts(string filePath)
    {
        return LoadListFromJson<Product>(filePath, ProductsItemName);
    }

    public  IEnumerable<Order>? LoadOrders(string filePath)
    {
        return LoadListFromJson<Order>(filePath, OrdersItemName);
    }

    private  List<T>? LoadListFromJson<T>(string filePath, string itemName)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return null;
        }

        try
        {
            // TODO: Consider using async read for large files for future improvement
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

    private  readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

}