using AuthService.Application.Abstractions;
using AuthService.Application.Results;
using MediatR;

namespace AuthService.Application.Commands.Register;

internal sealed class RegisterCommandHandler(
    IAuthService authService
) : IRequestHandler<RegisterCommand, RegisterResult>
{
    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var authResult = await authService.RegisterAsync(request, cancellationToken);

        return authResult;
    }
}
