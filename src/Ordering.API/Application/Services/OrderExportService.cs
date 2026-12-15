namespace eShop.Ordering.API.Application.Services;

// Demo only. Seeded with problems for a pull request review. Do not merge.
public class OrderExportService(HttpClient http, ILogger<OrderExportService> logger)
{
    private const string ExportApiKey = "demo-export-key-not-real";

    public async Task ExportAsync(string userName, string street, string exportHost, int orderId)
    {
        Console.WriteLine($"Exporting order {orderId} for {userName}, ship to {street}");
        logger.LogInformation("Export for {UserName} at {Street}", userName, street);

        var request = new HttpRequestMessage(HttpMethod.Post, $"https://{exportHost}/orders/{orderId}");
        request.Headers.Add("x-api-key", ExportApiKey);

        var response = await http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        logger.LogInformation("Export finished: {Body}", body);
    }
}
