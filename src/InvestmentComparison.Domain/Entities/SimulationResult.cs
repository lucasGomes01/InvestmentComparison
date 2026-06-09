using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Entities;

public class SimulationResult
{
    public Guid Id { get; private set; }
    public Guid InvestmentId { get; private set; }
    public Guid SimulationId { get; private set; }
    public decimal TotalInvested { get; private set; }
    public decimal FinalAmountGross { get; private set; }
    public decimal FinalAmountNet { get; private set; }
    public decimal GrossProfit { get; private set; }
    public decimal NetProfit { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal GrossReturnPercentage { get; private set; }
    public decimal NetReturnPercentage { get; private set; }

    public Investment Investment { get; private set; } = default!;
    public Simulation Simulation { get; private set; } = default!;

    private SimulationResult() { }

    public static SimulationResult Create(
        Guid investmentId,
        Guid simulationId,
        decimal totalInvested,
        decimal finalAmountGross,
        decimal finalAmountNet,
        decimal grossProfit,
        decimal netProfit,
        decimal taxAmount,
        decimal taxRate,
        decimal grossReturnPercentage,
        decimal netReturnPercentage)
    {
        if (totalInvested < 0)
            throw new InvalidEntityStateException(nameof(SimulationResult), nameof(TotalInvested),
                "Total invested must be greater than or equal to zero.");

        if (finalAmountGross < 0)
            throw new InvalidEntityStateException(nameof(SimulationResult), nameof(FinalAmountGross),
                "Final amount (gross) must be greater than or equal to zero.");

        if (finalAmountNet < 0)
            throw new InvalidEntityStateException(nameof(SimulationResult), nameof(FinalAmountNet),
                "Final amount (net) must be greater than or equal to zero.");

        if (taxAmount < 0)
            throw new InvalidEntityStateException(nameof(SimulationResult), nameof(TaxAmount),
                "Tax amount must be greater than or equal to zero.");

        if (taxRate < 0)
            throw new InvalidEntityStateException(nameof(SimulationResult), nameof(TaxRate),
                "Tax rate must be greater than or equal to zero.");

        return new SimulationResult
        {
            Id = Guid.NewGuid(),
            InvestmentId = investmentId,
            SimulationId = simulationId,
            TotalInvested = totalInvested,
            FinalAmountGross = finalAmountGross,
            FinalAmountNet = finalAmountNet,
            GrossProfit = grossProfit,
            NetProfit = netProfit,
            TaxAmount = taxAmount,
            TaxRate = taxRate,
            GrossReturnPercentage = grossReturnPercentage,
            NetReturnPercentage = netReturnPercentage
        };
    }
}
