namespace TheSizzlingHotProducts.Interfaces;

public interface ISalesCalculationService
{
    IEnumerable<SalesRecord> GetSalesForTheDay(string date, IEnumerable<Order> orders);

    IEnumerable<SalesRecord> GetSalesForPeriod(string startDate, string endDate, IEnumerable<Order> orders);
}