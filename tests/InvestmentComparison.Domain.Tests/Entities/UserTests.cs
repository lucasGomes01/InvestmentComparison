using FluentAssertions;
using InvestmentComparison.Domain.Entities;
using InvestmentComparison.Domain.Enums;
using InvestmentComparison.Domain.Exceptions;

namespace InvestmentComparison.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        var user = User.Create("João Silva", "joao@email.com", "hashed_password_123");

        user.Name.Should().Be("João Silva");
        user.Email.Should().Be("joao@email.com");
        user.PasswordHash.Should().Be("hashed_password_123");
    }

    [Fact]
    public void Create_ShouldGenerateNonEmptyId()
    {
        var user = User.Create("João Silva", "joao@email.com", "hashed_password_123");

        user.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_ShouldDefaultToUserRole()
    {
        var user = User.Create("João Silva", "joao@email.com", "hashed_password_123");

        user.Role.Should().Be(UserRole.User);
    }

    [Fact]
    public void Create_WithAdminRole_ShouldCreateAdminUser()
    {
        var user = User.Create("Admin User", "admin@email.com", "hashed_password_123", UserRole.Admin);

        user.Role.Should().Be(UserRole.Admin);
    }

    [Fact]
    public void Create_ShouldSetCreatedAtToUtcNow()
    {
        var before = DateTime.UtcNow;
        var user = User.Create("João Silva", "joao@email.com", "hashed_password_123");
        var after = DateTime.UtcNow;

        user.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ShouldThrowException(string? name)
    {
        var act = () => User.Create(name!, "joao@email.com", "hashed_password_123");

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Name");
    }

    [Fact]
    public void Create_WithNameTooShort_ShouldThrowException()
    {
        var act = () => User.Create("J", "joao@email.com", "hashed_password_123");

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("at least 2");
    }

    [Fact]
    public void Create_WithNameTooLong_ShouldThrowException()
    {
        var longName = new string('A', 151);
        var act = () => User.Create(longName, "joao@email.com", "hashed_password_123");

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("150");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyEmail_ShouldThrowException(string? email)
    {
        var act = () => User.Create("João Silva", email!, "hashed_password_123");

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Email");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@nouser.com")]
    [InlineData("noatsign")]
    public void Create_WithInvalidEmail_ShouldThrowException(string email)
    {
        var act = () => User.Create("João Silva", email, "hashed_password_123");

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Email");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyPasswordHash_ShouldThrowException(string? passwordHash)
    {
        var act = () => User.Create("João Silva", "joao@email.com", passwordHash!);

        act.Should().Throw<InvalidEntityStateException>()
            .Which.Message.Should().Contain("Password");
    }
}
