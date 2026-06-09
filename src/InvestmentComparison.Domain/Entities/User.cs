using System.Text.RegularExpressions;
using InvestmentComparison.Domain.Enums;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Entities;

public partial class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<Simulation> _simulations = [];
    public IReadOnlyCollection<Simulation> Simulations => _simulations.AsReadOnly();

    private readonly List<RefreshToken> _refreshTokens = [];
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    private User() { }

    public static User Create(string name, string email, string passwordHash, UserRole role = UserRole.User)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidEntityStateException(nameof(User), nameof(Name),
                "Name is required.");

        if (name.Trim().Length < 2)
            throw new InvalidEntityStateException(nameof(User), nameof(Name),
                "Name must be at least 2 characters.");

        if (name.Trim().Length > 150)
            throw new InvalidEntityStateException(nameof(User), nameof(Name),
                "Name must not exceed 150 characters.");

        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidEntityStateException(nameof(User), nameof(Email),
                "Email is required.");

        if (!EmailRegex().IsMatch(email.Trim()))
            throw new InvalidEntityStateException(nameof(User), nameof(Email),
                "Email format is invalid.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new InvalidEntityStateException(nameof(User), nameof(PasswordHash),
                "Password hash is required.");

        return new User
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();
}
