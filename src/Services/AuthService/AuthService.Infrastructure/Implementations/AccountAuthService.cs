using AuthService.Application.Abstractions;
using AuthService.Application.Commands.Login;
using AuthService.Application.Commands.Register;
using AuthService.Application.Results;
using AuthService.Application.Validation.Constants;
using AuthService.Core.Entities;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Implementations;

internal sealed class AccountAuthService(
    IPasswordHasherHelper passwordHasher,
    IJwtTokenGeneratorHelper jwtTokenGenerator,
    AuthDbContext context
) : IAuthService
{
    public async Task<LoginResult> LoginAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var account = await context.Accounts
            .Where(x => x.Email == command.Email)
            .FirstOrDefaultAsync(cancellationToken);

        if (account == null)
            return new LoginResult(false, CommonValidationMessages.InvalidCredentials, null);

        var isValidPassword = passwordHasher.VerifyPassword(command.Password, account.PasswordHash);

        if (!isValidPassword)
            return new LoginResult(false, CommonValidationMessages.InvalidCredentials, null);

        var token = jwtTokenGenerator.GenerateJwtToken(account);

        return new LoginResult(true, null, token);
    }

    public async Task<RegisterResult> RegisterAsync(RegisterCommand command, CancellationToken cancellationToken = default)
    {
        var isAccountExists = await context.Accounts.AnyAsync(x => x.Email == command.Email, cancellationToken);

        if (isAccountExists)
            return new RegisterResult(false, CommonValidationMessages.AccountAlreadyExists);

        var passwordHash = passwordHasher.GeneratePasswordHash(command.Password);

        var account = new AccountEntity
        {
            Name = command.Name,
            Email = command.Email,
            PasswordHash = passwordHash,
        };

        try
        {
            await context.Accounts.AddAsync(account, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        catch (DbUpdateException)
        {
            return new RegisterResult(false, CommonValidationMessages.AccountIsCreating);
        }

        return new RegisterResult(true, null);
    }
}
