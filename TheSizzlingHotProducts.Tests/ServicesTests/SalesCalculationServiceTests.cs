using TheSizzlingHotProducts.Services;

namespace TheSizzlingHotProducts.Tests.ServicesTests;

[TestFixture]
public class SalesCalculationServiceTests
{
    private SalesCalculationService _salesCalcService = null!;

    [SetUp]
    public void SetUp()
    {
        _salesCalcService = new SalesCalculationService();
    }

    [Test]
    public void GetSalesForTheDay_SingleCompletedOrderSingleProduct_ReturnsOneSale()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForTheDay_SingleOrderContainsSameProductManyQuantities_CountsProductOnce()
    {
        var orders = new[]
        {
            new Order(
                "O1",
                "C1",
                [new("P1", 5)],
                "19/07/2021",
                "Completed")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForTheDay_SameCustomerSameProductSameDayAcrossMultipleOrders_CountsProductOnce()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C1", "19/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForTheDay_SameCustomerSameProductDifferenceDayAcrossMultipleOrders_CountsProductOnRequestDay()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C1", "20/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForTheDay_DifferentCustomersSameProductSameDay_CountsMultipleSales()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C2", "19/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(2));
    }

    [Test]
    public void GetSalesForTheDay_OrderStatusNotCompleted_CountCompletedSalesOnly()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O3", "C3", "19/07/2021", "Pending", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForTheDay_OrderStatusCaseInsensitive_CountAllCompletedSales()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O3", "C3", "19/07/2021", "completed", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(2));

    }

    [Test]
    public void GetSalesForTheDay_InvalidDate_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _salesCalcService.GetSalesForTheDay("invalid-date", []).ToList());
    }

    [Test]
    public void GetSalesForTheDay_NoMatchingDateSales_ReturnsEmpty()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("20/07/2021", orders).ToList();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForTheDay_CancelledOrderIdExists_CompletedOrderWithSameOrderIdIsExcluded()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C2", "19/07/2021", "Completed", "P1"),
            CreateOrder("O1", "C1", "20/07/2021", "Cancelled", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForTheDay_OrderEntriesIsNull_DoesNotThrowAndDoesNotCountSales()
    {
        var orders = new[]
        {
            new Order("O1", "C1", null, "19/07/2021", "Completed")
        };

        Assert.DoesNotThrow(() => _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList());

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForTheDay_OrderEntriesIsEmpty_DoesNotThrowAndDoesNotCountSales()
    {
        var orders = new[]
        {
            new Order("O1", "C1", new List<Entry>(), "19/07/2021", "Completed")
        };

        Assert.DoesNotThrow(() => _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList());

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForTheDay_OrderDateIsEmpty_IgnoresOrder()
    {
        var orders = new[]
        {
            new Order("O1", "C1", [new Entry("P1", 1)], string.Empty, "Completed")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForPeriod_InclusiveBoundaryDates_CountsOrdersOnStartAndEnd()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C2", "21/07/2021", "Completed", "P1"),
            CreateOrder("O3", "C3", "22/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForPeriod("19/07/2021", "21/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(2));
    }

    [Test]
    public void GetSalesForPeriod_SameCustomerSameProductDifferentDates_ReturnValidSalesInPeriod()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C1", "20/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForPeriod("19/07/2021", "20/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(2));
    }

    [Test]
    public void GetSalesForPeriod_OrderOutSideDateRange_ReturnInRangeSales()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "18/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C2", "20/07/2021", "Completed", "P1"),
            CreateOrder("O3", "C3", "23/07/2021", "Completed", "P1")
        };

        var result = _salesCalcService.GetSalesForPeriod("19/07/2021", "22/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
    }

    [Test]
    public void GetSalesForPeriod_StartDateAfterEndDate_ThrowsArgumentException()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "20/07/2021", "Completed", "P1")
        };

        var ex = Assert.Throws<ArgumentException>(() => _salesCalcService.GetSalesForPeriod("21/07/2021", "19/07/2021", orders).ToList());
        Assert.That(ex!.Message, Does.Contain(Constants.RangeValidationMessage));
    }

    [Test]
    public void GetSalesForPeriod_CancelledOrderOutsideRange_StillCreditsAgainstInRangeCompletedOrder()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "20/07/2021", "Completed", "P1"),
            CreateOrder("O1", "C1", "25/07/2021", "Cancelled", "P1")
        };

        var result = _salesCalcService.GetSalesForPeriod("19/07/2021", "21/07/2021", orders).ToList();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForPeriod_NonPaddedDateFormat_ThrowsArgumentException()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "2/07/2021", "Completed", "P1"),
            CreateOrder("O2", "C2", "10/07/2021", "Completed", "P1")
        };

        var ex = Assert.Throws<ArgumentException>(() => _salesCalcService.GetSalesForPeriod("2/07/2021", "10/07/2021", orders).ToList());
        Assert.That(ex!.Message, Does.Contain($"Please provide valid date(s) in {Constants.DateFormat} format."));
    }

    [Test]
    public void GetSalesForTheDay_EmptyCustomerIdAcrossMultipleOrders_IgnoresOrders()
    {
        var orders = new[]
        {
            new Order("O1", string.Empty, [new Entry("P1", 1)], "19/07/2021", "Completed"),
            new Order("O2", string.Empty, [new Entry("P1", 3)], "19/07/2021", "Completed")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForTheDay_DuplicateOrderIdWithCancelledOrder_IngoreOrdersWithSameOrderId()
    {
        var orders = new[]
        {
            CreateOrder("ODUP", "C1", "19/07/2021", "Completed", "P1"),
            CreateOrder("ODUP", "C2", "19/07/2021", "Completed", "P1"),
            CreateOrder("ODUP", "C3", "20/07/2021", "Cancelled", "P1")
        };

        var result = _salesCalcService.GetSalesForTheDay("19/07/2021", orders).ToList();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetSalesForPeriod_OrderDateIsInvalid_IgnoresInvalidOrderDate()
    {
        var orders = new[]
        {
            CreateOrder("O1", "C1", "19/07/2021", "Completed", "P1"),
            new Order("O2", "C2", [new Entry("P1", 1)], "2021-07-20", "Completed")
        };

        var result = _salesCalcService.GetSalesForPeriod("19/07/2021", "21/07/2021", orders).ToList();

        Assert.That(GetTotalSales(result, "P1"), Is.EqualTo(1));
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

    private static int GetTotalSales(IEnumerable<SalesRecord> records, string productId)
    {
        return records.FirstOrDefault(r => r.ProductId == productId)?.TotalSales ?? 0;
    }
}