using Moq;
using TheSizzlingHotProducts.Services;
namespace TheSizzlingHotProducts.Tests.ServicesTests;

[TestFixture]
public class TopProductServiceTests
{
    private Mock<ISalesCalculationService> _salesCalculationServiceMock = null!;
    private TopProductService _topProductService = null!;

    private List<Product> _products = null!;

    [SetUp]
    public void SetUp()
    {
        _salesCalculationServiceMock = new Mock<ISalesCalculationService>();
        _topProductService = new TopProductService(_salesCalculationServiceMock.Object);
        _products =
        [
            new Product("P1", "Hammer"),
            new Product("P2", "BBQ"),
            new Product("P3", "Solar Kit")
        ];
    }

    [Test]
    public void GetTopProductOfTheDay_ValidDateAndSalesRecords_ReturnsHighestSalesProductName()
    {
        var date = "21/07/2021";
        var orders = new[]
        {
            CreateOrder("O1", "C1", date, "Completed", "P1"),
            CreateOrder("O2", "C2", date, "Completed", "P2"),
            CreateOrder("O3", "C3", date, "Completed", "P2")
        };
        var salesRecords = new[]
        {
            new SalesRecord("P1", 1),
            new SalesRecord("P2", 2)
        };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfTheDay(date, _products, orders);

        Assert.That(result, Is.EqualTo("BBQ"));
    }

    [Test]
    public void GetTopProductOfTheDay_SameTotalSalesAcrossProducts_ReturnsAlphabeticallyFirstProductName()
    {
        var date = "21/07/2021";

        var orders = new[]
        {
            CreateOrder("O1", "C1", date, "Completed", "P1"),
            CreateOrder("O2", "C2", date, "Completed", "P2"),
        };
        var salesRecords = new[]
        {
            new SalesRecord("P1", 1),
            new SalesRecord("P2", 1)
        };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfTheDay(date, _products, orders);

        Assert.That(result, Is.EqualTo("BBQ"));
    }

    [Test]
    public void GetTopProductOfTheDay_NoSalesRecords_ReturnsEmptyString()
    {
        var date = "21/07/2021";
        var orders = Array.Empty<Order>();

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns([]);

        var result = _topProductService.GetTopProductOfTheDay(date, _products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfTheDay_EmptyProducts_ReturnsEmptyString()
    {
        var date = "21/07/2021";
        var products = Array.Empty<Product>();
        var orders = Array.Empty<Order>();

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns([new SalesRecord("P1", 1)]);

        var result = _topProductService.GetTopProductOfTheDay(date, products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfTheDay_NullProducts_ThrowsArgumentNullException()
    {
        var date = "21/07/2021";
        var orders = Array.Empty<Order>();

        Assert.Throws<ArgumentNullException>(() =>
            _topProductService.GetTopProductOfTheDay(date, null!, orders));
    }

    [Test]
    public void GetTopProductOfTheDay_NullOrders_ThrowsArgumentNullException()
    {
        var date = "21/07/2021";

        Assert.Throws<ArgumentNullException>(() =>
            _topProductService.GetTopProductOfTheDay(date, _products, null!));
    }

    [Test]
    public void GetTopProductOfTheDay_SalesRecordProductIdNotFoundInProducts_ReturnsEmptyString()
    {
        var date = "21/07/2021";
        var orders = Array.Empty<Order>();
        var salesRecords = new[] { new SalesRecord("P999", 3) };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfTheDay(date, _products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfTheDay_TiedSalesWithUnknownAndKnownProduct_ReturnsKnownProduct()
    {
        var date = "21/07/2021";
        var orders = Array.Empty<Order>();
        var salesRecords = new[]
        {
            new SalesRecord("P404", 3),
            new SalesRecord("P1", 3)
        };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfTheDay(date, _products, orders);

        Assert.That(result, Is.EqualTo("Hammer"));
    }

    [Test]
    public void GetTopProductOfTheDay_ValidInput_CallsSalesCalculationServiceOnceWithSameArguments()
    {
        var date = "21/07/2021";
        var orders = new[] { CreateOrder("O1", "C1", date, "Completed", "P1") };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForTheDay(date, orders))
            .Returns([new SalesRecord("P1", 1)]);

        _ = _topProductService.GetTopProductOfTheDay(date, _products, orders);

        _salesCalculationServiceMock.Verify(
            service => service.GetSalesForTheDay(date, orders),
            Times.Once);
    }

    [Test]
    public void GetTopProductOfThePeriod_ValidDateRangeAndSalesRecords_ReturnsHighestSalesProductName()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var orders = new[]
{
            CreateOrder("O1", "C1", startDate, "Completed", "P1"),
            CreateOrder("O2", "C2", endDate, "Completed", "P2"),
            CreateOrder("O3", "C3", endDate, "Completed", "P2"),
        };
        var salesRecords = new[]
        {
            new SalesRecord("P1", 1),
            new SalesRecord("P2", 2)
        };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        Assert.That(result, Is.EqualTo("BBQ"));
    }

    [Test]
    public void GetTopProductOfThePeriod_SameTotalSalesAcrossProducts_ReturnsAlphabeticallyFirstProductName()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";

        var orders = new[]
{
            CreateOrder("O1", "C1", startDate, "Completed", "P1"),
            CreateOrder("O2", "C2", endDate, "Completed", "P2")
        };
        var salesRecords = new[]
        {
            new SalesRecord("P1", 1),
            new SalesRecord("P2", 1)
        };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        Assert.That(result, Is.EqualTo("BBQ"));
    }

    [Test]
    public void GetTopProductOfThePeriod_NoSalesRecords_ReturnsEmptyString()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var orders = Array.Empty<Order>();

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns([]);

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfThePeriod_SalesRecordProductIdNotFoundInProducts_ReturnsEmptyString()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var orders = Array.Empty<Order>();
        var salesRecords = new[] { new SalesRecord("P999", 3) };

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns(salesRecords);

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfThePeriod_ValidInput_CallsSalesCalculationServiceOnceWithSameArguments()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var orders = Array.Empty<Order>();

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns([new SalesRecord("P1", 1)]);

        _ = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        _salesCalculationServiceMock.Verify(
            service => service.GetSalesForPeriod(startDate, endDate, orders),
            Times.Once);
    }

    [Test]
    public void GetTopProductOfThePeriod_StartDateAfterEndDate_ReturnsEmptyString()
    {
        var startDate = "21/07/2021";
        var endDate = "19/07/2021";
        var orders = Array.Empty<Order>();
        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns([]);

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfThePeriod_OrderOutSideDateRange_ReturnsEmptyString()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var orders = new[]
        {
            CreateOrder("O1", "C1", "18/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C2", "22/07/2021", "Completed", "P1")
            };
        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns([]);

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfThePeriod_EmptyProducts_ReturnsEmptyString()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var products = Array.Empty<Product>();
        var orders = Array.Empty<Order>();

        _salesCalculationServiceMock
            .Setup(service => service.GetSalesForPeriod(startDate, endDate, orders))
            .Returns(new[] { new SalesRecord("P1", 10) });

        var result = _topProductService.GetTopProductOfThePeriod(startDate, endDate, products, orders);

        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetTopProductOfThePeriod_NullProducts_ThrowsArgumentNullException()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var orders = Array.Empty<Order>();

        Assert.Throws<ArgumentNullException>(() =>
            _topProductService.GetTopProductOfThePeriod(startDate, endDate, null!, orders));
    }

    [Test]
    public void GetTopProductOfThePeriod_NullOrders_ThrowsArgumentNullException()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";

        Assert.Throws<ArgumentNullException>(() =>
            _topProductService.GetTopProductOfThePeriod(startDate, endDate, _products, null!));
    }

    private static Order CreateOrder(
        string orderId,
        string customerId,
        string date,
        string status,
        params string[] productIds)
    {
        var entries = productIds.Select(id => new Entry(id, 1)).ToList();

        return new Order(
            orderId,
            customerId,
            entries,
            date,
            status);
    }
}
