using FluentAssertions;
using InvestmentComparison.Domain.Entities;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Tests.Entities;

public class ReportTests
{
    private readonly Guid _simulationId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateReport()
    {
        var before = DateTime.UtcNow;
        var report = Report.Create(_simulationId, "/app/reports/report.pdf", "report.pdf", 1024);
        var after = DateTime.UtcNow;

        report.Id.Should().NotBeEmpty();
        report.SimulationId.Should().Be(_simulationId);
        report.FilePath.Should().Be("/app/reports/report.pdf");
        report.FileName.Should().Be("report.pdf");
        report.FileSizeBytes.Should().Be(1024);
        report.GeneratedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyFilePath_ShouldThrowException(string? filePath)
    {
        var act = () => Report.Create(_simulationId, filePath!, "report.pdf", 1024);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("File path");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyFileName_ShouldThrowException(string? fileName)
    {
        var act = () => Report.Create(_simulationId, "/app/reports/report.pdf", fileName!, 1024);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("File name");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Create_WithZeroOrNegativeFileSize_ShouldThrowException(long fileSize)
    {
        var act = () => Report.Create(_simulationId, "/app/reports/report.pdf", "report.pdf", fileSize);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("File size");
    }
}
