using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Entities;

public class Investment
{
    public Guid Id { get; private set; }
    public Guid SimulationId { get; private set; }
    public string Name { get; private set; } = default!;
    public decimal AnnualRate { get; private set; }

    public Simulation Simulation { get; private set; } = default!;

    private Investment() { }

    public static Investment Create(Guid simulationId, string name, decimal annualRate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidEntityStateException(nameof(Investment), nameof(Name),
                "Name is required.");

        if (name.Length > 100)
            throw new InvalidEntityStateException(nameof(Investment), nameof(Name),
                "Name must not exceed 100 characters.");

        if (annualRate < -50m)
            throw new InvalidEntityStateException(nameof(Investment), nameof(AnnualRate),
                "Annual rate must be at least -50%.");

        if (annualRate > 200m)
            throw new InvalidEntityStateException(nameof(Investment), nameof(AnnualRate),
                "Annual rate must not exceed 200%.");

        return new Investment
        {
            Id = Guid.NewGuid(),
            SimulationId = simulationId,
            Name = name.Trim(),
            AnnualRate = annualRate
        };
    }
}
