using TheSizzlingHotProducts.IO;
using TheSizzlingHotProducts.Services;

namespace TheSizzlingHotProducts;

public class AppRunner(
    IDataLoader dataLoader,
    ITopProductService topProductService
    )
{
    private const string FailedToLoadMessage = "Failed to load products or orders.";
    private const string NoValidDateMessage = "Please provide valid date(s).";
    private const string NoSalesDataMessage = "No sales data available for required date(s).";
    public void Run(string[] args)
    {
        if (!TryValidateArgs(args, out var validationError))
        {
            Console.WriteLine(validationError);
            return;
        }

        var startDate = args[0];
        var endDate = args.Length == 2 ? args[1] : "";

        var products = dataLoader.LoadProducts(Constants.ProductsFilePath);
        var orders = dataLoader.LoadOrders(Constants.OrdersFilePath);

        if (products == null || orders == null)
        {
            Console.WriteLine(FailedToLoadMessage);
            return;
        }
        var result = string.IsNullOrWhiteSpace(endDate)
            ? topProductService.GetTopProductOfTheDay(startDate, products, orders)
            : topProductService.GetTopProductOfThePeriod(startDate, endDate, products, orders);

        PrintResults(startDate, endDate, result);
    }

    private static bool TryValidateArgs(string[] args, out string validationError)
    {

        if (args.Length == 0 || args.Length > 2)
        {
            validationError = NoValidDateMessage;
            return false;
        }

        if (args.Length == 1)
        {
            return DateHelper.TryValidateDate(args[0], out validationError);
        }

        return DateHelper.TryValidateDateRange(args[0], args[1], out validationError);
    }

    private static void PrintResults(string startDate, string? endDate, string productName)
    {

        if (string.IsNullOrWhiteSpace(productName))
        {
            Console.WriteLine(NoSalesDataMessage);
            return;
        }
        if (string.IsNullOrWhiteSpace(endDate))
        {
            Console.WriteLine($"Top sizzling hot product on {startDate} is: {productName}");
        }
        else
        {
            Console.WriteLine($"Top sizzling hot product from {startDate} to {endDate} is: {productName}");
        }
    }
}