namespace TheSizzlingHotProducts.IO;

public interface IDataLoader
{
    IEnumerable<Product>? LoadProducts(string filePath);

    IEnumerable<Order>? LoadOrders(string filePath);
}