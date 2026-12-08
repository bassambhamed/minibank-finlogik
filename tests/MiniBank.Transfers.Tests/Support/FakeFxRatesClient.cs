using MiniBank.Transfers.Clients;

namespace MiniBank.Transfers.Tests.Support;

/// <summary>Doublure du service FxRates : seules les paires déclarées par le test existent.</summary>
public sealed class FakeFxRatesClient : IFxRatesClient
{
    private readonly Dictionary<(string From, string To), decimal> _rates = new();

    public bool Unavailable { get; set; }

    public FakeFxRatesClient WithRate(string from, string to, decimal rate)
    {
        _rates[(from, to)] = rate;
        return this;
    }

    public Task<FxLookup> GetRateAsync(string from, string to, CancellationToken cancellationToken)
    {
        if (Unavailable)
        {
            return Task.FromResult(new FxLookup(FxLookupStatus.ProviderUnavailable));
        }

        return Task.FromResult(_rates.TryGetValue((from, to), out var rate)
            ? new FxLookup(FxLookupStatus.Found, new FxRateQuote(from, to, rate, DateTimeOffset.UtcNow, "Doublure"))
            : new FxLookup(FxLookupStatus.UnsupportedPair));
    }
}
