using MiniBank.Transfers.Domain;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class TransferFeeCalculatorTests
{
    [Fact]
    public void SameCurrency_UsesFixedFee()
    {
        Assert.Equal(0.50m, TransferFeeCalculator.Compute(425m, crossCurrency: false));
    }

    [Fact]
    public void CrossCurrency_AppliesMinimumFee()
    {
        Assert.Equal(2.00m, TransferFeeCalculator.Compute(100m, crossCurrency: true));
    }

    [Theory]
    [InlineData(425, 2.13)]
    [InlineData(445, 2.23)]
    public void CrossCurrency_RoundsHalfCentUp(decimal amount, decimal expectedFee)
    {
        Assert.Equal(expectedFee, TransferFeeCalculator.Compute(amount, crossCurrency: true));
    }
}
