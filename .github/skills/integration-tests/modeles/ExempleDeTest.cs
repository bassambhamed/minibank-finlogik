using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

// Modèle : une fabrique par test, des comptes déclarés dans la doublure,
// une requête HTTP, puis le code HTTP et le titre du ProblemDetails.
public class ExampleTests
{
    [Fact]
    public async Task Post_with_a_zero_amount_returns_400()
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
}
