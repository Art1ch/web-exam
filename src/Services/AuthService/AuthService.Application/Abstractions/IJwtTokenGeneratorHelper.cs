using AuthService.Core.Entities;

namespace AuthService.Application.Abstractions;

public interface IJwtTokenGeneratorHelper
{
    string GenerateJwtToken(AccountEntity account);
}
