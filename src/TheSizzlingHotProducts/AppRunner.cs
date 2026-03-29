using TheSizzlingHotProducts.IO;
using TheSizzlingHotProducts.Services;

namespace TheSizzlingHotProducts;

public class AppRunner(
    IDataLoader dataLoader,
    ITopProductService topProductService
    )
{
    public void Run(string[] args)
    {
        if (args.Length == 0 || args.Length > 2)
        {
            Console.WriteLine("Please provide valid date(s).");
            return;
        }
        var startDate = args[0];
        var endDate = args.Length == 2 ? args[1] : "";

        var products = dataLoader.LoadProducts(Constants.ProductsFilePath);
        var orders = dataLoader.LoadOrders(Constants.OrdersFilePath);

        if (products == null || orders == null)
        {
            Console.WriteLine("Failed to load products or orders.");
            return;
        }
        var result = string.IsNullOrWhiteSpace(endDate)
            ? topProductService.GetTopProductOfTheDay(startDate, products, orders)
            : topProductService.GetTopProductOfThePeriod(startDate, endDate, products, orders);

        PrintResults(startDate, endDate, result);
    }

    private static void PrintResults(string startDate, string? endDate, string productName)
    {

        if (string.IsNullOrWhiteSpace(productName))
        {
            Console.WriteLine("No sales data available for required date(s).");
            return;
        }
        if (string.IsNullOrWhiteSpace(endDate))
        {
            Console.WriteLine($"The sizzling hot product on {startDate} is: {productName}");
        }
        else
        {
            Console.WriteLine($"The sizzling hot product from {startDate} to {endDate} is: {productName}");
        }
    }
}