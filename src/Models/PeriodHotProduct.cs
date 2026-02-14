namespace SizzlingHotProducts.Models;

public class PeriodHotProduct
{
    public required DateOnly PeriodStart { get; init; }
    public required DateOnly PeriodEnd { get; init; }
    public required string ProductId { get; init; }
    public required string ProductName { get; init; }
    public required int SalesCount { get; init; }
}
