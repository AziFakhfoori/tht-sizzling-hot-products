using TheSizzlingHotProducts;
using TheSizzlingHotProducts.IO;

Console.WriteLine("The Sizzling Hot Products!!!");

var products = DataLoader.LoadProducts(Constants.ProductsFilePath);

var orders = DataLoader.LoadOrders(Constants.OrdersFilePath);

ResultOutput.PrintTopProductOfTheDay("21/07/2021", products ?? [], orders ?? []);

ResultOutput.PrintTopProductOfThePeriod("19/07/2021", "21/07/2021", products ?? [], orders ?? []);