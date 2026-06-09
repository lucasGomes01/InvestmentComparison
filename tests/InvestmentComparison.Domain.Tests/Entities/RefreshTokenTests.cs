using FluentAssertions;
using InvestmentComparison.Domain.Entities;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Tests.Entities;

public class RefreshTokenTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateToken()
    {
        var userId = Guid.NewGuid();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        var token = RefreshToken.Create(userId, "valid-token-string", expiresAt);

        token.Id.Should().NotBeEmpty();
        token.UserId.Should().Be(userId);
        token.Token.Should().Be("valid-token-string");
        token.ExpiresAt.Should().Be(expiresAt);
        token.RevokedAt.Should().BeNull();
    }

    [Fact]
    public void IsExpired_WhenBeforeExpiration_ShouldReturnFalse()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddHours(1));

        token.IsExpired.Should().BeFalse();
    }

    [Fact]
    public void IsRevoked_WhenNotRevoked_ShouldReturnFalse()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddHours(1));

        token.IsRevoked.Should().BeFalse();
    }

    [Fact]
    public void IsActive_WhenValidAndNotRevoked_ShouldReturnTrue()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddHours(1));

        token.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Revoke_ShouldSetRevokedAt()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddHours(1));

        var before = DateTime.UtcNow;
        token.Revoke();
        var after = DateTime.UtcNow;

        token.IsRevoked.Should().BeTrue();
        token.IsActive.Should().BeFalse();
        token.RevokedAt.Should().NotBeNull();
        token.RevokedAt!.Value.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public void Revoke_WhenAlreadyRevoked_ShouldThrowException()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddHours(1));
        token.Revoke();

        var act = () => token.Revoke();

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("already been revoked");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyToken_ShouldThrowException(string? tokenValue)
    {
        var act = () => RefreshToken.Create(Guid.NewGuid(), tokenValue!, DateTime.UtcNow.AddHours(1));

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Token");
    }
}
