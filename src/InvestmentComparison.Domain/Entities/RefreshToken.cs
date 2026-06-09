using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = default!;
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt is not null;
    public bool IsActive => !IsRevoked && !IsExpired;

    public User User { get; private set; } = default!;

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string token, DateTime expiresAt)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidEntityStateException(nameof(RefreshToken), nameof(Token),
                "Token is required.");

        if (expiresAt <= DateTime.UtcNow)
            throw new InvalidEntityStateException(nameof(RefreshToken), nameof(ExpiresAt),
                "Expiration date must be in the future.");

        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = token,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
            RevokedAt = null
        };
    }

    public void Revoke()
    {
        if (IsRevoked)
            throw new InvalidEntityStateException(nameof(RefreshToken),
                "Token has already been revoked.");

        RevokedAt = DateTime.UtcNow;
    }
}
