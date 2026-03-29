using TheSizzlingHotProducts.Interfaces;

namespace TheSizzlingHotProducts.Services;

public class SalesCalculationService : ISalesCalculationService
{
    public IEnumerable<SalesRecord> GetSalesForTheDay(string date, IEnumerable<Order> orders)
    {
        return CalculateSales(orders, order =>
            string.Equals(order.Date, date, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<SalesRecord> GetSalesForPeriod(string startDate, string endDate, IEnumerable<Order> orders)
    {
        return CalculateSales(orders, order =>
            string.Compare(order.Date, startDate, StringComparison.OrdinalIgnoreCase) >= 0
            && string.Compare(order.Date, endDate, StringComparison.OrdinalIgnoreCase) <= 0);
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
            .SelectMany(order => (order.Entries ?? [])
                .Select(entry =>
                (
                    order.Date,
                    order.CustomerId,
                    ProductId: entry.Id
                )))
            .Distinct();
    }
}