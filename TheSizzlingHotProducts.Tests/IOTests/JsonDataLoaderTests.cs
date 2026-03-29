using TheSizzlingHotProducts.IO;

namespace TheSizzlingHotProducts.Tests.IOTests;

[TestFixture]
[NonParallelizable]
public class JsonDataLoaderTests
{
    private JsonDataLoader _loader = null!;

    [SetUp]
    public void SetUp()
    {
        _loader = new JsonDataLoader();
    }

    [Test]
    public void LoadProducts_FileDoesNotExist_ReturnsNullAndPrintsMessage()
    {
        var path = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid()}.json");

        var output = CaptureConsoleOutput(() =>
        {
            var result = _loader.LoadProducts(path);
            Assert.That(result, Is.Null);
        });

        Assert.That(output, Does.Contain("File not found:"));
        Assert.That(output, Does.Contain(path));
    }

    [Test]
    public void LoadProducts_ValidJson_ReturnsProducts()
    {
        const string json = """
            [
              { "id": "P1", "name": "Hammer" },
              { "id": "P2", "name": "BBQ" }
            ]
            """;

        var path = CreateTempJsonFile(json);

        try
        {
            var result = _loader.LoadProducts(path)?.ToList();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result![0].Id, Is.EqualTo("P1"));
            Assert.That(result[0].Name, Is.EqualTo("Hammer"));
            Assert.That(result[1].Id, Is.EqualTo("P2"));
            Assert.That(result[1].Name, Is.EqualTo("BBQ"));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void LoadOrders_ValidJson_ReturnsOrders()
    {
        const string json = """
            [
              {
                "orderId": "O1",
                "customerId": "C1",
                "entries": [
                  { "id": "P1", "quantity": 2 }
                ],
                "date": "19/07/2021",
                "status": "Completed"
              }
            ]
            """;

        var path = CreateTempJsonFile(json);

        try
        {
            var result = _loader.LoadOrders(path)?.ToList();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result![0].OrderId, Is.EqualTo("O1"));
            Assert.That(result[0].CustomerId, Is.EqualTo("C1"));
            Assert.That(result[0].Entries, Is.Not.Null);
            Assert.That(result[0].Entries, Has.Count.EqualTo(1));
            Assert.That(result[0].Entries![0].Id, Is.EqualTo("P1"));
            Assert.That(result[0].Entries[0].Quantity, Is.EqualTo(2));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void LoadProducts_InvalidJson_ReturnsNullAndPrintsError()
    {
        const string json = """
            [
              { "id": "P1", "name": "Hammer"
            """;

        var path = CreateTempJsonFile(json);

        try
        {
            var output = CaptureConsoleOutput(() =>
            {
                var result = _loader.LoadProducts(path);
                Assert.That(result, Is.Null);
            });

            Assert.That(output, Does.Contain("Error loading products:"));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void LoadProducts_PropertyNamesWithDifferentCase_AreDeserialized()
    {
        const string json = """
            [
              { "ID": "P9", "NAME": "Solar Kit" }
            ]
            """;

        var path = CreateTempJsonFile(json);

        try
        {
            var result = _loader.LoadProducts(path)?.ToList();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result![0].Id, Is.EqualTo("P9"));
            Assert.That(result[0].Name, Is.EqualTo("Solar Kit"));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string CreateTempJsonFile(string json)
    {
        var path = Path.Combine(Path.GetTempPath(), $"json-loader-{Guid.NewGuid()}.json");
        File.WriteAllText(path, json);
        return path;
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
