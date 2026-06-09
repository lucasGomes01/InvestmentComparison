using InvestmentComparison.Domain.Enums;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Entities;

public class Simulation
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal InitialAmount { get; private set; }
    public decimal MonthlyContribution { get; private set; }
    public int Years { get; private set; }
    public SimulationStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public User User { get; private set; } = default!;
    public Report? Report { get; private set; }

    private readonly List<Investment> _investments = [];
    public IReadOnlyCollection<Investment> Investments => _investments.AsReadOnly();

    private readonly List<SimulationResult> _results = [];
    public IReadOnlyCollection<SimulationResult> Results => _results.AsReadOnly();

    private Simulation() { }

    public static Simulation Create(
        Guid userId,
        decimal initialAmount,
        decimal monthlyContribution,
        int years,
        IReadOnlyList<(string Name, decimal AnnualRate)> investments)
    {
        if (initialAmount < 0)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(InitialAmount),
                "Initial amount must be greater than or equal to zero.");

        if (initialAmount > 100_000_000m)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(InitialAmount),
                "Initial amount must not exceed 100,000,000.");

        if (monthlyContribution < 0)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(MonthlyContribution),
                "Monthly contribution must be greater than or equal to zero.");

        if (monthlyContribution > 1_000_000m)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(MonthlyContribution),
                "Monthly contribution must not exceed 1,000,000.");

        if (initialAmount + monthlyContribution <= 0)
            throw new InvalidEntityStateException(nameof(Simulation),
                "Initial amount plus monthly contribution must be greater than zero.");

        if (years < 1)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Years),
                "Years must be at least 1.");

        if (years > 50)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Years),
                "Years must not exceed 50.");

        if (investments is null || investments.Count == 0)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Investments),
                "At least one investment is required.");

        if (investments.Count > 10)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Investments),
                "A simulation must not have more than 10 investments.");

        var simulation = new Simulation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            InitialAmount = initialAmount,
            MonthlyContribution = monthlyContribution,
            Years = years,
            Status = SimulationStatus.Pending,
            ErrorMessage = null,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = null
        };

        foreach (var (name, annualRate) in investments)
        {
            var investment = Investment.Create(simulation.Id, name, annualRate);
            simulation._investments.Add(investment);
        }

        return simulation;
    }

    public void MarkAsProcessing()
    {
        if (Status != SimulationStatus.Pending)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Status),
                $"Cannot transition to Processing from {Status}. Only Pending simulations can be processed.");

        Status = SimulationStatus.Processing;
    }

    public void MarkAsCompleted(IEnumerable<SimulationResult> results)
    {
        if (Status != SimulationStatus.Processing)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Status),
                $"Cannot transition to Completed from {Status}. Only Processing simulations can be completed.");

        var resultList = results.ToList();
        if (resultList.Count == 0)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Results),
                "At least one result is required to complete a simulation.");

        foreach (var result in resultList)
        {
            _results.Add(result);
        }

        Status = SimulationStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorMessage)
    {
        if (Status != SimulationStatus.Processing)
            throw new InvalidEntityStateException(nameof(Simulation), nameof(Status),
                $"Cannot transition to Failed from {Status}. Only Processing simulations can fail.");

        if (string.IsNullOrWhiteSpace(errorMessage))
            throw new InvalidEntityStateException(nameof(Simulation), nameof(ErrorMessage),
                "Error message is required when marking a simulation as failed.");

        Status = SimulationStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }
}
