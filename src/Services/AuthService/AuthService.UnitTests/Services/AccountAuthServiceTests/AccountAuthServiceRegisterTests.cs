using AuthService.Application.Abstractions;
using AuthService.Application.Commands.Register;
using AuthService.Application.Validation.Constants;
using AuthService.Core.Entities;
using AuthService.Infrastructure.Context;
using AuthService.Infrastructure.Implementations;
using AuthService.UnitTests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace AuthService.UnitTests.Services.AccountAuthServiceTests;

public sealed class AccountAuthServiceRegisterTests
{
    private readonly AuthDbContext _context;
    private readonly Mock<IPasswordHasherHelper> _passwordHasherHelper = new();
    private readonly Mock<IJwtTokenGeneratorHelper> _jwtTokenGeneratorHelper = new();
    private readonly AccountAuthService _authService;

    public AccountAuthServiceRegisterTests()
    {
        _context = AuthDbContextFixture.Create();
        _authService = new AccountAuthService(_passwordHasherHelper.Object, _jwtTokenGeneratorHelper.Object, _context);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailIsNew_CreatesAccount()
    {
        // Arrange
        _passwordHasherHelper
            .Setup(x => x.GeneratePasswordHash("some_password"))
            .Returns("hashed_password");

        var command = new RegisterCommand("John Doe", "johndoe@example.com", "some_password");

        // Act
        var result = await _authService.RegisterAsync(command);

        // Assert
        result.IsSucceed.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();

        var account = await _context.Accounts.SingleAsync(x => x.Email == "johndoe@example.com");

        account.Name.Should().Be("John Doe");
        account.PasswordHash.Should().Be("hashed_password");
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsAccountAlreadyExists()
    {
        // Arrange
        _context.Accounts.Add(new AccountEntity
        {
            Name = "John Doe",
            Email = "doefamily@example.com",
            PasswordHash = "hashed_password",
        });
        await _context.SaveChangesAsync();

        var command = new RegisterCommand("Jane Doe", "doefamily@example.com", "some_password");

        // Act
        var result = await _authService.RegisterAsync(command);

        // Assert
        result.IsSucceed.Should().BeFalse();
        result.ErrorMessage.Should().Be(CommonValidationMessages.AccountAlreadyExists);

        _passwordHasherHelper.Verify(x => x.GeneratePasswordHash(It.IsAny<string>()), Times.Never);
        _context.Accounts.Count().Should().Be(1);
    }

    [Fact]
    public async Task RegisterAsync_WhenConcurrentRequestsUsingSameEmail_ReturnsAccountIsCreating()
    {
        // Arrange
        _passwordHasherHelper
            .Setup(x => x.GeneratePasswordHash("some_password"))
            .Returns("hashed_password");

        var contextMock = new Mock<AuthDbContext>(
            new DbContextOptionsBuilder<AuthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options
        )
        {
            CallBase = true
        };

        contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DbUpdateException());

        var command = new RegisterCommand("John Doe", "johndoe@example.com", "some_password");

        var authService = new AccountAuthService(
            _passwordHasherHelper.Object,
            _jwtTokenGeneratorHelper.Object,
            contextMock.Object
        );

        // Act
        var result = await authService.RegisterAsync(command);

        // Assert
        result.IsSucceed.Should().BeFalse();
        result.ErrorMessage.Should().Be(CommonValidationMessages.AccountIsCreating);
    }
}
