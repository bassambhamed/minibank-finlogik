using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Application;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class DailyLimitEndpointTests
{
    [Fact]
    public async Task Get_limits_for_existing_account_returns_utc_daily_totals()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var yesterdayResponse = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m }, ct);
        factory.Clock.UtcNow = new DateTimeOffset(2025, 1, 2, 0, 0, 0, TimeSpan.Zero);
        var todayResponse = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 250m }, ct);

        var response = await client.GetAsync("/api/transfers/limits/ACC-0001", ct);

        Assert.Equal(HttpStatusCode.Created, yesterdayResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, todayResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var summary = await response.Content.ReadFromJsonAsync<DailyLimitSummary>(ct);
        Assert.NotNull(summary);
        Assert.Equal(10_000m, summary.DailyLimit);
        Assert.Equal(250m, summary.SentToday);
        Assert.Equal(9_750m, summary.Remaining);
    }

    [Fact]
    public async Task Get_limits_for_unknown_account_returns_404_problem_details()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/transfers/limits/ACC-404", ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Compte introuvable", problem!.Title);
    }
}
