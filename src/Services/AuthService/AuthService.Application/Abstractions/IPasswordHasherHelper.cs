namespace AuthService.Application.Abstractions;

public interface IPasswordHasherHelper
{
    string GeneratePasswordHash(string password);
    bool VerifyPassword(string password, string passwordHash);
}
