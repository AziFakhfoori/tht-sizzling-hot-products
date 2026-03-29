using Moq;
using TheSizzlingHotProducts.IO;
using TheSizzlingHotProducts.Services;
using System.Globalization;

namespace TheSizzlingHotProducts.Tests;

[TestFixture]
[NonParallelizable]
public class AppRunnerTests
{
    private Mock<IDataLoader> _dataLoaderMock = null!;
    private Mock<ITopProductService> _topProductServiceMock = null!;
    private AppRunner _appRunner = null!;

    [SetUp]
    public void SetUp()
    {
        _dataLoaderMock = new Mock<IDataLoader>();
        _topProductServiceMock = new Mock<ITopProductService>();
        _appRunner = new AppRunner(_dataLoaderMock.Object, _topProductServiceMock.Object);
    }

    [Test]
    public void Run_NoArgs_PrintsValidationMessageAndReturns()
    {
        var output = CaptureConsoleOutput(() => _appRunner.Run([]));

        Assert.That(output, Does.Contain(Constants.NoValidDateMessage));
        _dataLoaderMock.Verify(loader => loader.LoadProducts(It.IsAny<string>()), Times.Never);
        _dataLoaderMock.Verify(loader => loader.LoadOrders(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Run_MoreThanTwoArgs_PrintsValidationMessageAndReturns()
    {
        var output = CaptureConsoleOutput(() => _appRunner.Run(["19/07/2021", "20/07/2021", "21/07/2021"]));

        Assert.That(output, Does.Contain(Constants.NoValidDateMessage));
        _dataLoaderMock.Verify(loader => loader.LoadProducts(It.IsAny<string>()), Times.Never);
        _dataLoaderMock.Verify(loader => loader.LoadOrders(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Run_LoadProductsReturnsNull_PrintsLoadFailureAndReturns()
    {
        _dataLoaderMock
            .Setup(loader => loader.LoadProducts(It.IsAny<string>()))
            .Returns((IEnumerable<Product>?)null);
        _dataLoaderMock
            .Setup(loader => loader.LoadOrders(It.IsAny<string>()))
            .Returns([]);

        var output = CaptureConsoleOutput(() => _appRunner.Run(["19/07/2021"]));

        Assert.That(output, Does.Contain(Constants.FailedToLoadMessage));
        _topProductServiceMock.Verify(service => service.GetTopProductOfTheDay(It.IsAny<string>(), It.IsAny<IEnumerable<Product>>(), It.IsAny<IEnumerable<Order>>()), Times.Never);
        _topProductServiceMock.Verify(service => service.GetTopProductOfThePeriod(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<Product>>(), It.IsAny<IEnumerable<Order>>()), Times.Never);
    }

    [Test]
    public void Run_LoadOrdersReturnsNull_PrintsLoadFailureAndReturns()
    {
        _dataLoaderMock
            .Setup(loader => loader.LoadProducts(It.IsAny<string>()))
            .Returns(Array.Empty<Product>());
        _dataLoaderMock
            .Setup(loader => loader.LoadOrders(It.IsAny<string>()))
            .Returns((IEnumerable<Order>?)null);

        var output = CaptureConsoleOutput(() => _appRunner.Run(["19/07/2021"]));

        Assert.That(output, Does.Contain(Constants.FailedToLoadMessage));
        _topProductServiceMock.Verify(service => service.GetTopProductOfTheDay(It.IsAny<string>(), It.IsAny<IEnumerable<Product>>(), It.IsAny<IEnumerable<Order>>()), Times.Never);
        _topProductServiceMock.Verify(service => service.GetTopProductOfThePeriod(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<Product>>(), It.IsAny<IEnumerable<Order>>()), Times.Never);
    }

    [Test]
    public void Run_OneDate_UsesDailyFlowAndPrintsDailyResult()
    {
        var date = "19/07/2021";
        var products = new[] { new Product("P1", "Hammer") };
        var orders = new[] { new Order("O1", "C1", [new Entry("P1", 1)], date, "Completed") };

        _dataLoaderMock
            .Setup(loader => loader.LoadProducts(It.IsAny<string>()))
            .Returns(products);
        _dataLoaderMock
            .Setup(loader => loader.LoadOrders(It.IsAny<string>()))
            .Returns(orders);
        _topProductServiceMock
            .Setup(service => service.GetTopProductOfTheDay(date, products, orders))
            .Returns("Hammer");

        var output = CaptureConsoleOutput(() => _appRunner.Run([date]));

        Assert.That(output, Does.Contain("Top sizzling hot product on 19/07/2021 is: Hammer"));
        _topProductServiceMock.Verify(service => service.GetTopProductOfTheDay(date, products, orders), Times.Once);
        _topProductServiceMock.Verify(service => service.GetTopProductOfThePeriod(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<Product>>(), It.IsAny<IEnumerable<Order>>()), Times.Never);
    }

    [Test]
    public void Run_TwoDates_UsesPeriodFlowAndPrintsPeriodResult()
    {
        var startDate = "19/07/2021";
        var endDate = "21/07/2021";
        var products = new[] { new Product("P2", "BBQ") };
        var orders = new[] { new Order("O2", "C2", [new Entry("P2", 1)], endDate, "Completed") };

        _dataLoaderMock
            .Setup(loader => loader.LoadProducts(It.IsAny<string>()))
            .Returns(products);
        _dataLoaderMock
            .Setup(loader => loader.LoadOrders(It.IsAny<string>()))
            .Returns(orders);
        _topProductServiceMock
            .Setup(service => service.GetTopProductOfThePeriod(startDate, endDate, products, orders))
            .Returns("BBQ");

        var output = CaptureConsoleOutput(() => _appRunner.Run([startDate, endDate]));

        Assert.That(output, Does.Contain("Top sizzling hot product from 19/07/2021 to 21/07/2021 is: BBQ"));
        _topProductServiceMock.Verify(service => service.GetTopProductOfThePeriod(startDate, endDate, products, orders), Times.Once);
        _topProductServiceMock.Verify(service => service.GetTopProductOfTheDay(It.IsAny<string>(), It.IsAny<IEnumerable<Product>>(), It.IsAny<IEnumerable<Order>>()), Times.Never);
    }

    [Test]
    public void Run_ServiceReturnsEmpty_PrintsNoSalesMessage()
    {
        var date = "19/07/2021";
        var products = new[] { new Product("P1", "Hammer") };
        var orders = new[] { new Order("O1", "C1", [new Entry("P1", 1)], date, "Completed") };

        _dataLoaderMock
            .Setup(loader => loader.LoadProducts(It.IsAny<string>()))
            .Returns(products);
        _dataLoaderMock
            .Setup(loader => loader.LoadOrders(It.IsAny<string>()))
            .Returns(orders);
        _topProductServiceMock
            .Setup(service => service.GetTopProductOfTheDay(date, products, orders))
            .Returns(string.Empty);

        var output = CaptureConsoleOutput(() => _appRunner.Run([date]));

        Assert.That(output, Does.Contain("No sales data available for required date(s)."));
    }

    [Test]
    public void Run_InvalidStartDateFormat_PrintsValidationMessageAndReturns()
    {
        var output = CaptureConsoleOutput(() => _appRunner.Run(["2021-07-19"]));

        Assert.That(output, Does.Contain($"Please provide valid date(s) in {Constants.DateFormat} format."));
        _dataLoaderMock.Verify(loader => loader.LoadProducts(It.IsAny<string>()), Times.Never);
        _dataLoaderMock.Verify(loader => loader.LoadOrders(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Run_InvalidEndDateFormat_PrintsValidationMessageAndReturns()
    {
        var output = CaptureConsoleOutput(() => _appRunner.Run(["19/07/2021", "2021-07-21"]));

        Assert.That(output, Does.Contain($"Please provide valid date(s) in {Constants.DateFormat} format."));
        _dataLoaderMock.Verify(loader => loader.LoadProducts(It.IsAny<string>()), Times.Never);
        _dataLoaderMock.Verify(loader => loader.LoadOrders(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Run_StartDateAfterEndDate_PrintsRangeValidationAndReturns()
    {
        var output = CaptureConsoleOutput(() => _appRunner.Run(["21/07/2021", "19/07/2021"]));

        Assert.That(output, Does.Contain(Constants.RangeValidationMessage));
        _dataLoaderMock.Verify(loader => loader.LoadProducts(It.IsAny<string>()), Times.Never);
        _dataLoaderMock.Verify(loader => loader.LoadOrders(It.IsAny<string>()), Times.Never);
    }

    private static string CaptureConsoleOutput(Action action)
    {
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            action();
            return writer.ToString();
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }
}
