namespace TheSizzlingHotProducts.Services;

public class SalesCalculationService : ISalesCalculationService
{
    public IEnumerable<SalesRecord> GetSalesForTheDay(string date, IEnumerable<Order> orders)
    {
        if (!DateHelper.TryValidateDate(date, out var validationError))
        {
            throw new ArgumentException(validationError, nameof(date));
        }

        return CalculateSales(orders, order => DateHelper.IsSameDate(order.Date, date));
    }

    public IEnumerable<SalesRecord> GetSalesForPeriod(string startDate, string endDate, IEnumerable<Order> orders)
    {
        if (!DateHelper.TryValidateDateRange(startDate, endDate, out var validationError))
        {
            throw new ArgumentException(validationError);
        }

        return CalculateSales(orders, order => DateHelper.IsDateInRange(order.Date, startDate, endDate));
    }

    private IEnumerable<SalesRecord> CalculateSales(IEnumerable<Order> orders,
    Func<Order, bool> datePredicate)
    {
        var cancelledOrders = GetCancelledOrderIds(orders);
        var scopedOrders = orders.Where(datePredicate);
        var validOrders = GetValidOrders(scopedOrders, cancelledOrders);
        var distinctPurchases = GetDistinctPurchases(validOrders);
        return distinctPurchases
            .GroupBy(purchase => purchase.ProductId)
            .Select(group => new SalesRecord(
                ProductId: group.Key,
                TotalSales: group.Count()
            ));
    }

    private IEnumerable<Order> GetValidOrders(IEnumerable<Order> orders, HashSet<string> cancelledOrderIds)
    {
        return orders.Where(order =>
            order.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase)
            && !cancelledOrderIds.Contains(order.OrderId));
    }

    private HashSet<string> GetCancelledOrderIds(IEnumerable<Order> orders)
    {
        return orders
            .Where(order => order.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            .Select(order => order.OrderId)
            .Where(orderId => !string.IsNullOrEmpty(orderId))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private IEnumerable<(string Date, string CustomerId, string ProductId)> GetDistinctPurchases(IEnumerable<Order> orders)
    {
        return orders
            .Where(IsOrderEligibleForDistinctPurchase)
            .SelectMany(order => order.Entries!
                .Select(entry =>
                (
                    order.Date,
                    order.CustomerId,
                    ProductId: entry.Id
                )))
            .Distinct();
    }

    private static bool IsOrderEligibleForDistinctPurchase(Order order)
    {
        if (!DateHelper.IsValidDate(order.Date)
            || string.IsNullOrWhiteSpace(order.CustomerId)
            || order.Entries == null
            || order.Entries.Count == 0)
        {
            return false;
        }

        return order.Entries.All(entry => entry != null && !string.IsNullOrWhiteSpace(entry.Id));
    }
}