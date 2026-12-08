using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Xunit;

namespace MiniBank.EndToEnd.Tests;

public class TransferGatewayTests
{
    [Fact]
    public async Task Post_cross_currency_transfer_through_gateway_returns_created_transfer_with_fx_quote()
    {
        var ct = TestContext.Current.CancellationToken;
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MiniBank_AppHost>(ct);
        await using var app = await builder.BuildAsync(ct);
        await app.StartAsync(ct);
        await app.ResourceNotifications.WaitForResourceHealthyAsync("gateway", ct);
        using var client = app.CreateHttpClient("gateway");

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0016", amount = 425m }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var transfer = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        var quote = transfer.GetProperty("fxQuote");
        Assert.Equal(JsonValueKind.Object, quote.ValueKind);
        Assert.Equal("EUR", quote.GetProperty("from").GetString());
        Assert.Equal("USD", quote.GetProperty("to").GetString());
    }
}
