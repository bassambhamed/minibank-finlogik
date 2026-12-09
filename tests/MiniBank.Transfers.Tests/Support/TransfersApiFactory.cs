using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MiniBank.Transfers.Clients;

namespace MiniBank.Transfers.Tests.Support;

public sealed class TransfersApiFactory(int seedTransfers = 0) : WebApplicationFactory<Program>
{
    public FakeAccountsClient Accounts { get; } = new();

    public FakeFxRatesClient FxRates { get; } = new();

    public AdjustableTimeProvider Clock { get; } =
        new(new DateTimeOffset(2025, 1, 1, 23, 59, 59, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Seed:TransferCount", seedTransfers.ToString());
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);
            services.AddSingleton<IAccountsClient>(Accounts);
            services.AddSingleton<IFxRatesClient>(FxRates);
        });
    }
}
