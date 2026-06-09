using FluentAssertions;
using InvestmentComparison.Domain.Enums;

namespace InvestmentComparison.Domain.Tests.Enums;

public class SimulationStatusTests
{
    [Fact]
    public void SimulationStatus_ShouldHaveFourValues()
    {
        Enum.GetValues<SimulationStatus>().Should().HaveCount(4);
    }

    [Theory]
    [InlineData(SimulationStatus.Pending)]
    [InlineData(SimulationStatus.Processing)]
    [InlineData(SimulationStatus.Completed)]
    [InlineData(SimulationStatus.Failed)]
    public void SimulationStatus_ShouldContainExpectedValue(SimulationStatus status)
    {
        Enum.IsDefined(status).Should().BeTrue();
    }
}
