namespace TheSizzlingHotProducts;

public record Product(
    string Id,
    string Name
);

public record Order(
    string OrderId,
    string CustomerId,
    List<Entry>? Entries,
    string Date,
    string Status
);

public record Entry(
    string Id,
    int Quantity
);

public record SalesRecord(
    string ProductId,
    int TotalSales,
    string ProductName = ""
);