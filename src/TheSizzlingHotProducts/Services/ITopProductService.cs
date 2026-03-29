namespace TheSizzlingHotProducts.Services;

/// <summary>
/// Support different top product selection strategies
/// For the current requirement, it only have one strategy follows business rules in README.md, 
/// but it can easily add new strategies in the future if needed, 
/// e.g., NewTopProductService which resolves tied sales by product Id.
/// </summary>
public interface ITopProductService
{
    string GetTopProductOfTheDay(string date, IEnumerable<Product> products, IEnumerable<Order> orders);

    string GetTopProductOfThePeriod(string startDate, string endDate, IEnumerable<Product> products, IEnumerable<Order> orders);
}