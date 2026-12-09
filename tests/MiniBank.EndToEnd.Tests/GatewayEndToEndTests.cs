using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MiniBank.EndToEnd.Tests;

public class GatewayEndToEndTests
{
    [Fact]
    public async Task Get_seeded_account_through_gateway_returns_account()
    {
        var ct = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MiniBank_AppHost>(ct);
        await using var app = await appHost.BuildAsync(ct);
        await app.StartAsync(ct);

        var notifications = app.Services.GetRequiredService<ResourceNotificationService>();
        await notifications.WaitForResourceHealthyAsync("gateway", ct);
        using var client = app.CreateHttpClient("gateway");

        using var response = await client.GetAsync("/api/accounts/ACC-0001", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var account = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        Assert.Equal("ACC-0001", account.GetProperty("id").GetString());
    }
}
