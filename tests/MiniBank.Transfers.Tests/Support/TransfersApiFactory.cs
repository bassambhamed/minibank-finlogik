using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using MiniBank.Transfers.Clients;

namespace MiniBank.Transfers.Tests.Support;

/// <summary>Démarre Transfers en mémoire avec des doublures d'Accounts et de FxRates.</summary>
public sealed class TransfersApiFactory(int seedTransfers = 0) : WebApplicationFactory<Program>
{
    public FakeAccountsClient Accounts { get; } = new();

    public FakeFxRatesClient FxRates { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Seed:TransferCount", seedTransfers.ToString());
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IAccountsClient>(Accounts);
            services.AddSingleton<IFxRatesClient>(FxRates);
        });
    }
}
