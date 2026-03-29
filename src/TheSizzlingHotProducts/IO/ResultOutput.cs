using TheSizzlingHotProducts.Interfaces;
using TheSizzlingHotProducts.Services;

namespace TheSizzlingHotProducts.IO;

public static class ResultOutput
{
    private static readonly ITopProductService TopProductFinderService = new TopProductService(new SalesCalculationService());

    public static void PrintTopProductOfTheDay(string date, IEnumerable<Product> products, IEnumerable<Order> orders)
    {
        var productName = TopProductFinderService.GetTopProductOfTheDay(date, products ?? [], orders ?? []);
        if (string.IsNullOrEmpty(productName))
        {
            Console.WriteLine($"No sales data available for {date}.");
        }
        else
        {
            Console.WriteLine($"The sizzling hot product on {date} is: {productName}");
        }
    }

    public static void PrintTopProductOfThePeriod(string startDate, string endDate, IEnumerable<Product> products, IEnumerable<Order> orders)
    {
        var productName = TopProductFinderService.GetTopProductOfThePeriod(startDate, endDate, products ?? [], orders ?? []);
        if (string.IsNullOrEmpty(productName))
        {
            Console.WriteLine($"No sales data available from {startDate} to {endDate}.");
        }
        else
        {
            Console.WriteLine($"The sizzling hot product from {startDate} to {endDate} is: {productName}");
        }
    }
}