using TheSizzlingHotProducts.Interfaces;

namespace TheSizzlingHotProducts.Services;

public class TopProductService(ISalesCalculationService salesCalculator) : ITopProductService
{
    private readonly ISalesCalculationService _salesCalculator = salesCalculator;

    public string GetTopProductOfTheDay(string date, IEnumerable<Product> products, IEnumerable<Order> orders)
    {
        var salesRecords = _salesCalculator
            .GetSalesForTheDay(date, orders);
        var topProduct = GetTopProductWithName(salesRecords, products);
        return topProduct;
    }

    public string GetTopProductOfThePeriod(string startDate, string endDate, IEnumerable<Product> products, IEnumerable<Order> orders)
    {
        var salesRecords = _salesCalculator
            .GetSalesForPeriod(startDate, endDate, orders);
        var topProduct = GetTopProductWithName(salesRecords, products);
        return topProduct;
    }

    private string GetTopProductWithName(IEnumerable<SalesRecord> salesRecords, IEnumerable<Product> products)
    {
        var topProductId = salesRecords.Select(record => record.ProductName != null
            ? record with
            {
                ProductName = products.FirstOrDefault(p => p.Id == record.ProductId)?.Name
            ?? "Unknown Product"
            } : record)
            .OrderByDescending(record => record.TotalSales)
            .ThenBy(record => record.ProductName)
            .FirstOrDefault()?.ProductId;
        var topProduct = products.FirstOrDefault(product => product.Id == topProductId);
        return topProduct != null
            ? topProduct.Name
            : string.Empty;
    }
}