namespace TheSizzlingHotProducts;

public static class Constants
{
    public const string ProductsFilePath = "../../inputs/products.json";
    public const string OrdersFilePath = "../../inputs/orders.json";
    public const string DateFormat = "dd/MM/yyyy";
    public const string RangeValidationMessage = "Start date must be on or before end date.";
    public const string FailedToLoadMessage = "Failed to load products or orders.";
    public const string NoValidDateMessage = "Please provide valid date(s).";
    public const string NoSalesDataMessage = "No sales data available for required date(s).";
}