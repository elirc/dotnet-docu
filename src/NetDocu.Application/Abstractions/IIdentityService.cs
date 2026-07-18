using NetDocu.Application.Auth;

namespace NetDocu.Application.Abstractions;

public interface IIdentityService
{
    Task<AuthResponse> RegisterAsync(string name, string email, string password, CancellationToken cancellationToken);
    Task<AuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken);
    Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
}
