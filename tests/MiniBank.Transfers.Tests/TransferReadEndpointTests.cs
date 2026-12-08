using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Application;
using MiniBank.Transfers.Data;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class TransferReadEndpointTests
{
    [Fact]
    public async Task Get_history_without_account_id_returns_400_problem_details()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/transfers", ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Le paramètre accountId est obligatoire", problem!.Title);
    }

    [Fact]
    public async Task Get_history_for_seeded_account_clamps_paging_and_gets_transfer()
    {
        var ct = TestContext.Current.CancellationToken;
        const int seedTransfers = 2_000;
        var accountId = DemoHistory.Generate(seedTransfers, DateTimeOffset.UtcNow)
            .GroupBy(row => row.Transfer.SourceAccountId)
            .First(group => group.Count() > 1)
            .Key;
        await using var factory = new TransfersApiFactory(seedTransfers);
        var client = factory.CreateClient();

        var historyResponse = await client.GetAsync($"/api/transfers?accountId={accountId}&page=0&pageSize=0", ct);

        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        var history = await historyResponse.Content.ReadFromJsonAsync<TransferHistoryPage>(ct);
        Assert.NotNull(history);
        Assert.Equal(1, history.Page);
        Assert.Equal(1, history.PageSize);
        Assert.True(history.HasMore);
        Assert.Single(history.Items);

        var transferResponse = await client.GetAsync($"/api/transfers/{history.Items[0].Id}", ct);

        Assert.Equal(HttpStatusCode.OK, transferResponse.StatusCode);
    }

    [Fact]
    public async Task Get_history_for_account_without_transfers_returns_empty_page()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/transfers?accountId=ACC-9999", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var history = await response.Content.ReadFromJsonAsync<TransferHistoryPage>(ct);
        Assert.NotNull(history);
        Assert.Empty(history.Items);
        Assert.False(history.HasMore);
    }

    [Fact]
    public async Task Get_unknown_transfer_returns_404_problem_details()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/transfers/{Guid.Empty}", ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Virement introuvable", problem!.Title);
    }
}
