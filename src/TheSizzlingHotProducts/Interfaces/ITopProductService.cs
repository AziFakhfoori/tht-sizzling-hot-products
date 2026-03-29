namespace TheSizzlingHotProducts.Interfaces;

public interface ITopProductService
{
    string GetTopProductOfTheDay(string date, IEnumerable<Product> products, IEnumerable<Order> orders);

    string GetTopProductOfThePeriod(string startDate, string endDate, IEnumerable<Product> products, IEnumerable<Order> orders);
}