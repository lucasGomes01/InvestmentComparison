using FluentAssertions;
using InvestmentComparison.Domain.Entities;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Tests.Entities;

public class SimulationResultTests
{
    private readonly Guid _investmentId = Guid.NewGuid();
    private readonly Guid _simulationId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateResult()
    {
        var result = SimulationResult.Create(
            _investmentId, _simulationId,
            totalInvested: 70_000m,
            finalAmountGross: 150_000m,
            finalAmountNet: 138_000m,
            grossProfit: 80_000m,
            netProfit: 68_000m,
            taxAmount: 12_000m,
            taxRate: 0.15m,
            grossReturnPercentage: 114.2857m,
            netReturnPercentage: 97.1429m);

        result.Id.Should().NotBeEmpty();
        result.InvestmentId.Should().Be(_investmentId);
        result.SimulationId.Should().Be(_simulationId);
        result.TotalInvested.Should().Be(70_000m);
        result.FinalAmountGross.Should().Be(150_000m);
        result.FinalAmountNet.Should().Be(138_000m);
        result.GrossProfit.Should().Be(80_000m);
        result.NetProfit.Should().Be(68_000m);
        result.TaxAmount.Should().Be(12_000m);
        result.TaxRate.Should().Be(0.15m);
        result.GrossReturnPercentage.Should().Be(114.2857m);
        result.NetReturnPercentage.Should().Be(97.1429m);
    }

    [Fact]
    public void Create_WithNegativeTotalInvested_ShouldThrowException()
    {
        var act = () => SimulationResult.Create(
            _investmentId, _simulationId,
            totalInvested: -1m,
            finalAmountGross: 100m, finalAmountNet: 90m,
            grossProfit: 10m, netProfit: 5m,
            taxAmount: 5m, taxRate: 0.15m,
            grossReturnPercentage: 10m, netReturnPercentage: 5m);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("TotalInvested");
    }

    [Fact]
    public void Create_WithNegativeFinalAmountGross_ShouldThrowException()
    {
        var act = () => SimulationResult.Create(
            _investmentId, _simulationId,
            totalInvested: 100m,
            finalAmountGross: -1m, finalAmountNet: 90m,
            grossProfit: 10m, netProfit: 5m,
            taxAmount: 5m, taxRate: 0.15m,
            grossReturnPercentage: 10m, netReturnPercentage: 5m);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("FinalAmountGross");
    }

    [Fact]
    public void Create_WithNegativeReturnPercentage_ShouldCreateResult()
    {
        var result = SimulationResult.Create(
            _investmentId, _simulationId,
            totalInvested: 100m,
            finalAmountGross: 80m, finalAmountNet: 70m,
            grossProfit: -20m, netProfit: -30m,
            taxAmount: 0m, taxRate: 0.15m,
            grossReturnPercentage: -20m, netReturnPercentage: -30m);

        result.GrossReturnPercentage.Should().Be(-20m);
        result.NetReturnPercentage.Should().Be(-30m);
    }
}
