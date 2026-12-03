using AuthService.Application.Commands.Login;
using AuthService.Application.Commands.Register;
using AuthService.Application.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.Controllers;

[Route("api/v1/auth")]
[ApiController]
public sealed class AuthController(
    ISender sender
) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<RegisterResult>> Register([FromBody] RegisterCommand command)
    {
        var commandResult = await sender.Send(command);

        return Ok(command);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResult>> Login([FromBody] LoginCommand command)
    {
        var commandResult = await sender.Send(command);

        return Ok(commandResult);
    }
}
