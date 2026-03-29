namespace TheSizzlingHotProducts.Services;

public class TopProductService(ISalesCalculationService salesCalculator) : ITopProductService
{
    private readonly ISalesCalculationService _salesCalculator = salesCalculator;

    public string GetTopProductOfTheDay(string date, IEnumerable<Product> products, IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(products,nameof(products));
        ArgumentNullException.ThrowIfNull(orders,nameof(orders));

        var salesRecords = _salesCalculator
            .GetSalesForTheDay(date, orders);

        return GetTopProductWithName(salesRecords, products);
    }

    public string GetTopProductOfThePeriod(string startDate, string endDate, IEnumerable<Product> products, IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(products,nameof(products));
        ArgumentNullException.ThrowIfNull(orders,nameof(orders));

        var salesRecords = _salesCalculator
            .GetSalesForPeriod(startDate, endDate, orders);

        return GetTopProductWithName(salesRecords, products);
    }

    private string GetTopProductWithName(IEnumerable<SalesRecord> salesRecords, IEnumerable<Product> products)
    {
        ArgumentNullException.ThrowIfNull(salesRecords,nameof(salesRecords));
        ArgumentNullException.ThrowIfNull(products,nameof(products));

        var productNameById = products
            .Where(product => !string.IsNullOrWhiteSpace(product.Id)
                && !string.IsNullOrWhiteSpace(product.Name))
            .GroupBy(product => product.Id, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Name, StringComparer.OrdinalIgnoreCase);

        if (!salesRecords.Any() || productNameById.Count == 0)
        {
            return string.Empty;
        }

        var topProductName = salesRecords
            .Where(record => !string.IsNullOrWhiteSpace(record.ProductId))
            .Select(record => new
            {
                record.TotalSales,
                ProductName = productNameById.GetValueOrDefault(record.ProductId)
            })
            .Where(record => !string.IsNullOrWhiteSpace(record.ProductName))
            .OrderByDescending(record => record.TotalSales)
            .ThenBy(record => record.ProductName, StringComparer.Ordinal)
            .Select(record => record.ProductName)
            .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(topProductName))
        {
            return string.Empty;
        }

        return topProductName;
    }
}