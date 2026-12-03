using AuthService.Application.Abstractions;
using AuthService.Application.Commands.Login;
using AuthService.Application.Validation.Constants;
using AuthService.Core.Entities;
using AuthService.Infrastructure.Context;
using AuthService.Infrastructure.Implementations;
using AuthService.UnitTests.Fixtures;
using FluentAssertions;
using Moq;

namespace AuthService.UnitTests.Services.AccountAuthServiceTests;

public sealed class AccountAuthServiceLoginTests
{
    private readonly AuthDbContext _context;
    private readonly Mock<IPasswordHasherHelper> _passwordHasherHelper = new();
    private readonly Mock<IJwtTokenGeneratorHelper> _jwtTokenGeneratorHelper = new();
    private readonly AccountAuthService _authService;

    public AccountAuthServiceLoginTests()
    {
        _context = AuthDbContextFixture.Create();
        _authService = new AccountAuthService( _passwordHasherHelper.Object, _jwtTokenGeneratorHelper.Object, _context);
    }

    [Fact]
    public async Task LoginAsync_WhenAccountDoesNotExist_ReturnsInvalidCredentials()
    {
        // Arrange
        var command = new LoginCommand("johndoe@example.com", "some_password");

        // Act
        var result = await _authService.LoginAsync(command);

        // Assert
        result.IsSucceed.Should().BeFalse();
        result.ErrorMessage.Should().Be(CommonValidationMessages.InvalidCredentials);
        result.AccessToken.Should().BeNull();

        _passwordHasherHelper.Verify(x => x.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        _jwtTokenGeneratorHelper.Verify(x => x.GenerateJwtToken(It.IsAny<AccountEntity>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordIsInvalid_ReturnsInvalidCredentials()
    {
        // Arrange
        var account = new AccountEntity
        {
            Name = "John Doe",
            Email = "johndoe@example.com",
            PasswordHash = "hashed-password",
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        _passwordHasherHelper
            .Setup(x => x.VerifyPassword("wrong_password", "hashed-password"))
            .Returns(false);

        var command = new LoginCommand("johndoe@example.com", "wrong_password");

        // Act
        var result = await _authService.LoginAsync(command);

        // Assert
        result.IsSucceed.Should().BeFalse();
        result.ErrorMessage.Should().Be(CommonValidationMessages.InvalidCredentials);
        result.AccessToken.Should().BeNull();

        _jwtTokenGeneratorHelper.Verify(x => x.GenerateJwtToken(It.IsAny<AccountEntity>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsAreValid_ReturnsToken()
    {
        // Arrange
        var account = new AccountEntity
        {
            Name = "John Doe",
            Email = "johndoe@example.com",
            PasswordHash = "hashed-password",
        };
        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        _passwordHasherHelper
            .Setup(x => x.VerifyPassword("valid_password", "hashed-password"))
            .Returns(true);

        _jwtTokenGeneratorHelper
            .Setup(x => x.GenerateJwtToken(It.IsAny<AccountEntity>()))
            .Returns("some-jwt-token");

        var command = new LoginCommand("johndoe@example.com", "valid_password");

        // Act
        var result = await _authService.LoginAsync(command);

        // Assert
        result.IsSucceed.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
        result.AccessToken.Should().Be("some-jwt-token");
        _jwtTokenGeneratorHelper.Verify(x => x.GenerateJwtToken(It.Is<AccountEntity>(x => x.Email == "johndoe@example.com")), Times.Once);
    }
}