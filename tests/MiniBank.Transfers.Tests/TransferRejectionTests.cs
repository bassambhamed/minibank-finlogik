using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Application;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class TransferRejectionTests
{
    [Fact]
    public async Task Post_with_zero_amount_returns_400()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 0m }, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Le montant doit être strictement positif", problem!.Title);
    }

    [Fact]
    public async Task Post_with_same_accounts_returns_400()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0001", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Les comptes source et cible doivent être différents", problem!.Title);
    }

    [Fact]
    public async Task Post_with_unknown_source_account_returns_404()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-404", targetAccountId = "ACC-0002", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Compte source introuvable", problem!.Title);
    }

    [Fact]
    public async Task Post_with_unknown_target_account_returns_404()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-404", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Compte cible introuvable", problem!.Title);
    }

    [Fact]
    public async Task Post_above_daily_limit_returns_422()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 20_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();
        var accepted = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 10_000m }, ct);

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 1m }, ct);

        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Plafond journalier dépassé", problem!.Title);
    }

    [Fact]
    public async Task Post_with_unsupported_currency_returns_422()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "MAD", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Devise non supportée", problem!.Title);
    }

    [Fact]
    public async Task Post_when_fx_provider_is_unavailable_returns_503()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "USD", 0m);
        factory.FxRates.Unavailable = true;
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Service de change indisponible", problem!.Title);
    }

    [Fact]
    public async Task Post_with_insufficient_funds_returns_409()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 100m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Solde insuffisant", problem!.Title);
    }

    [Fact]
    public async Task Post_with_same_currency_returns_created_transfer()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var transfer = await response.Content.ReadFromJsonAsync<TransferDto>(ct);
        Assert.NotNull(transfer);
        Assert.Equal(0.50m, transfer.Fee);
        Assert.Null(transfer.FxQuote);
    }

    [Fact]
    public async Task Post_with_supported_cross_currency_returns_created_transfer_with_quote()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "USD", 0m);
        factory.FxRates.WithRate("EUR", "USD", 1.1m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m, reference = "  invoice  " }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var transfer = await response.Content.ReadFromJsonAsync<TransferDto>(ct);
        Assert.NotNull(transfer);
        Assert.Equal(2.00m, transfer.Fee);
        Assert.Equal(110m, transfer.CreditedAmount);
        Assert.Equal("invoice", transfer.Reference);
        Assert.NotNull(transfer.FxQuote);
    }
}
