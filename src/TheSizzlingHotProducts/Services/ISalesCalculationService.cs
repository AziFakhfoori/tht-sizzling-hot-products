namespace TheSizzlingHotProducts.Services;

/// <summary>
/// Support different sales calculation strategies
/// For the current requirement, it only have one strategy implementation follows business rules in README.md, 
/// but it can easily add new strategies in the future if needed, 
/// e.g., NewSalesCalculationService which count sales by purchases regardless of customer Id.
/// </summary>
public interface ISalesCalculationService
{
    IEnumerable<SalesRecord> GetSalesForTheDay(string date, IEnumerable<Order> orders);

    IEnumerable<SalesRecord> GetSalesForPeriod(string startDate, string endDate, IEnumerable<Order> orders);
}