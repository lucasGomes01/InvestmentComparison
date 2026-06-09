using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Entities;

public class Report
{
    public Guid Id { get; private set; }
    public Guid SimulationId { get; private set; }
    public string FilePath { get; private set; } = default!;
    public string FileName { get; private set; } = default!;
    public long FileSizeBytes { get; private set; }
    public DateTime GeneratedAt { get; private set; }

    public Simulation Simulation { get; private set; } = default!;

    private Report() { }

    public static Report Create(Guid simulationId, string filePath, string fileName, long fileSizeBytes)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new InvalidEntityStateException(nameof(Report), nameof(FilePath),
                "File path is required.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new InvalidEntityStateException(nameof(Report), nameof(FileName),
                "File name is required.");

        if (fileSizeBytes <= 0)
            throw new InvalidEntityStateException(nameof(Report), nameof(FileSizeBytes),
                "File size must be greater than zero.");

        return new Report
        {
            Id = Guid.NewGuid(),
            SimulationId = simulationId,
            FilePath = filePath.Trim(),
            FileName = fileName.Trim(),
            FileSizeBytes = fileSizeBytes,
            GeneratedAt = DateTime.UtcNow
        };
    }
}
