using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NetDocu.Application.Abstractions;
using NetDocu.Application.Auth;
using NetDocu.Infrastructure.Identity;

namespace NetDocu.Infrastructure.Auth;

public sealed class IdentityService(
    UserManager<AppUser> userManager,
    IOptions<JwtOptions> jwtOptions) : IIdentityService
{
    public async Task<AuthResponse> RegisterAsync(string name, string email, string password, CancellationToken cancellationToken)
    {
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            UserName = email.Trim().ToLowerInvariant(),
            Email = email.Trim().ToLowerInvariant()
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        return await IssueTokensAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email.Trim().ToLowerInvariant())
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await IssueTokensAsync(user);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var user = await userManager.Users.SingleOrDefaultAsync(item => item.RefreshToken == refreshToken, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (user.RefreshTokenExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new UnauthorizedAccessException("Refresh token expired.");
        }

        return await IssueTokensAsync(user);
    }

    private async Task<AuthResponse> IssueTokensAsync(AppUser user)
    {
        var options = jwtOptions.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = DateTimeOffset.UtcNow;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim("name", user.Name)
        };

        var token = new JwtSecurityToken(
            options.Issuer,
            options.Audience,
            claims,
            now.UtcDateTime,
            now.AddMinutes(options.AccessTokenMinutes).UtcDateTime,
            credentials);

        user.RefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        user.RefreshTokenExpiresAt = now.AddDays(options.RefreshTokenDays);
        await userManager.UpdateAsync(user);

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.RefreshToken,
            new UserDto(user.Id, user.Name, user.Email ?? string.Empty));
    }
}
