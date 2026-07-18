using FluentValidation;
using MediatR;
using NetDocu.Application.Abstractions;

namespace NetDocu.Application.Auth;

public sealed record RegisterCommand(string Name, string Email, string Password) : IRequest<AuthResponse>;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Password).MinimumLength(8).MaximumLength(128);
    }
}

public sealed class RegisterCommandHandler(IIdentityService identityService) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken) =>
        identityService.RegisterAsync(request.Name, request.Email, request.Password, cancellationToken);
}
