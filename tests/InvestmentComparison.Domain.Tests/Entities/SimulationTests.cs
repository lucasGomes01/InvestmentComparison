using FluentAssertions;
using InvestmentComparison.Domain.Entities;
using InvestmentComparison.Domain.Enums;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Tests.Entities;

public class SimulationTests
{
    private readonly Guid _userId = Guid.NewGuid();

    private static IReadOnlyList<(string Name, decimal AnnualRate)> ValidInvestments() =>
    [
        ("CDB 100% CDI", 11.5m),
        ("Tesouro IPCA+", 9.2m)
    ];

    private static IReadOnlyList<(string Name, decimal AnnualRate)> SingleInvestment() =>
    [
        ("CDB 100% CDI", 11.5m)
    ];

    #region Create - Happy Path

    [Fact]
    public void Create_WithValidData_ShouldCreateSimulation()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 20, ValidInvestments());

        simulation.Id.Should().NotBeEmpty();
        simulation.UserId.Should().Be(_userId);
        simulation.InitialAmount.Should().Be(10_000m);
        simulation.MonthlyContribution.Should().Be(500m);
        simulation.Years.Should().Be(20);
        simulation.Investments.Should().HaveCount(2);
    }

    [Fact]
    public void Create_WithZeroMonthlyContribution_ShouldCreateSimulation()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 0m, 5, SingleInvestment());

        simulation.MonthlyContribution.Should().Be(0m);
    }

    [Fact]
    public void Create_ShouldSetStatusToPending()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());

        simulation.Status.Should().Be(SimulationStatus.Pending);
    }

    [Fact]
    public void Create_ShouldSetCreatedAtToUtcNow()
    {
        var before = DateTime.UtcNow;
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());
        var after = DateTime.UtcNow;

        simulation.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    #endregion

    #region Create - Validation Errors

    [Fact]
    public void Create_WithNegativeInitialAmount_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, -1m, 500m, 10, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Initial amount");
    }

    [Fact]
    public void Create_WithInitialAmountExceedingMax_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, 100_000_001m, 500m, 10, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("100,000,000");
    }

    [Fact]
    public void Create_WithNegativeMonthlyContribution_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, 10_000m, -1m, 10, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Monthly contribution");
    }

    [Fact]
    public void Create_WithMonthlyContributionExceedingMax_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, 10_000m, 1_000_001m, 10, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("1,000,000");
    }

    [Fact]
    public void Create_WithZeroAmountAndZeroContribution_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, 0m, 0m, 10, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("greater than zero");
    }

    [Fact]
    public void Create_WithZeroYears_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, 10_000m, 500m, 0, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Years");
    }

    [Fact]
    public void Create_WithYearsExceedingMax_ShouldThrowException()
    {
        var act = () => Simulation.Create(_userId, 10_000m, 500m, 51, SingleInvestment());

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("50");
    }

    [Fact]
    public void Create_WithEmptyInvestments_ShouldThrowException()
    {
        IReadOnlyList<(string, decimal)> empty = [];

        var act = () => Simulation.Create(_userId, 10_000m, 500m, 10, empty);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("investment");
    }

    [Fact]
    public void Create_WithMoreThanTenInvestments_ShouldThrowException()
    {
        var investments = Enumerable.Range(1, 11)
            .Select(i => ($"Investment {i}", 10m))
            .ToList()
            .AsReadOnly();

        var act = () => Simulation.Create(_userId, 10_000m, 500m, 10, investments);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("10");
    }

    #endregion

    #region MarkAsProcessing

    [Fact]
    public void MarkAsProcessing_WhenPending_ShouldChangeStatus()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());

        simulation.MarkAsProcessing();

        simulation.Status.Should().Be(SimulationStatus.Processing);
    }

    [Fact]
    public void MarkAsProcessing_WhenNotPending_ShouldThrowException()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());
        simulation.MarkAsProcessing();

        var act = () => simulation.MarkAsProcessing();

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Processing");
    }

    #endregion

    #region MarkAsCompleted

    [Fact]
    public void MarkAsCompleted_WhenProcessing_ShouldChangeStatusAndSetCompletedAt()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());
        simulation.MarkAsProcessing();

        var investmentId = simulation.Investments.First().Id;
        var results = new[]
        {
            SimulationResult.Create(
                investmentId, simulation.Id,
                totalInvested: 70_000m, finalAmountGross: 150_000m, finalAmountNet: 138_000m,
                grossProfit: 80_000m, netProfit: 68_000m,
                taxAmount: 12_000m, taxRate: 0.15m,
                grossReturnPercentage: 114.2857m, netReturnPercentage: 97.1429m)
        };

        var before = DateTime.UtcNow;
        simulation.MarkAsCompleted(results);
        var after = DateTime.UtcNow;

        simulation.Status.Should().Be(SimulationStatus.Completed);
        simulation.CompletedAt.Should().NotBeNull();
        simulation.CompletedAt!.Value.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        simulation.Results.Should().HaveCount(1);
    }

    [Fact]
    public void MarkAsCompleted_WhenNotProcessing_ShouldThrowException()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());

        var act = () => simulation.MarkAsCompleted([]);

        act.Should().Throw<InvalidEntityStateException>();
    }

    #endregion

    #region MarkAsFailed

    [Fact]
    public void MarkAsFailed_WhenProcessing_ShouldChangeStatusAndSetErrorMessage()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());
        simulation.MarkAsProcessing();

        var before = DateTime.UtcNow;
        simulation.MarkAsFailed("Calculation engine timeout.");
        var after = DateTime.UtcNow;

        simulation.Status.Should().Be(SimulationStatus.Failed);
        simulation.ErrorMessage.Should().Be("Calculation engine timeout.");
        simulation.CompletedAt.Should().NotBeNull();
        simulation.CompletedAt!.Value.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public void MarkAsFailed_WhenNotProcessing_ShouldThrowException()
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());

        var act = () => simulation.MarkAsFailed("Some error");

        act.Should().Throw<InvalidEntityStateException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MarkAsFailed_WithEmptyErrorMessage_ShouldThrowException(string? errorMessage)
    {
        var simulation = Simulation.Create(_userId, 10_000m, 500m, 10, SingleInvestment());
        simulation.MarkAsProcessing();

        var act = () => simulation.MarkAsFailed(errorMessage!);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Error message");
    }

    #endregion
}
