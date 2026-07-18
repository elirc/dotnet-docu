using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NetDocu.Application.Auth;

namespace NetDocu.Api.Controllers;

[ApiController]
[EnableRateLimiting("public")]
[Route("api/v1/auth")]
[Route("auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public Task<AuthResponse> Register(RegisterCommand command, CancellationToken cancellationToken) =>
        mediator.Send(command, cancellationToken);

    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginCommand command, CancellationToken cancellationToken) =>
        mediator.Send(command, cancellationToken);

    [HttpPost("refresh")]
    public Task<AuthResponse> Refresh(RefreshTokenCommand command, CancellationToken cancellationToken) =>
        mediator.Send(command, cancellationToken);
}
