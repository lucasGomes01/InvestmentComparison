using FluentAssertions;
using InvestmentComparison.Domain.Entities;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Tests.Entities;

public class InvestmentTests
{
    private readonly Guid _simulationId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateInvestment()
    {
        var investment = Investment.Create(_simulationId, "CDB 100% CDI", 11.5m);

        investment.Id.Should().NotBeEmpty();
        investment.SimulationId.Should().Be(_simulationId);
        investment.Name.Should().Be("CDB 100% CDI");
        investment.AnnualRate.Should().Be(11.5m);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ShouldThrowException(string? name)
    {
        var act = () => Investment.Create(_simulationId, name!, 11.5m);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Name");
    }

    [Fact]
    public void Create_WithNameTooLong_ShouldThrowException()
    {
        var longName = new string('A', 101);
        var act = () => Investment.Create(_simulationId, longName, 11.5m);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("100");
    }

    [Fact]
    public void Create_WithAnnualRateBelowMin_ShouldThrowException()
    {
        var act = () => Investment.Create(_simulationId, "Test", -50.01m);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("-50");
    }

    [Fact]
    public void Create_WithAnnualRateAboveMax_ShouldThrowException()
    {
        var act = () => Investment.Create(_simulationId, "Test", 200.01m);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("200");
    }

    [Fact]
    public void Create_WithNegativeAnnualRate_ShouldCreateInvestment()
    {
        var investment = Investment.Create(_simulationId, "Poupança", -5.0m);

        investment.AnnualRate.Should().Be(-5.0m);
    }

    [Fact]
    public void Create_WithZeroAnnualRate_ShouldCreateInvestment()
    {
        var investment = Investment.Create(_simulationId, "Zero Rate", 0m);

        investment.AnnualRate.Should().Be(0m);
    }

    [Fact]
    public void Create_WithMaxAnnualRate_ShouldCreateInvestment()
    {
        var investment = Investment.Create(_simulationId, "High Yield", 200.0m);

        investment.AnnualRate.Should().Be(200.0m);
    }
}
