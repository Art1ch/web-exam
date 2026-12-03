using AuthService.Application.Abstractions;
using AuthService.Application.Results;
using MediatR;

namespace AuthService.Application.Commands.Login;

internal sealed class LoginCommandHandler(
    IAuthService authService
) : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var authResult = await authService.LoginAsync(request, cancellationToken);

        return authResult;
    }
}
