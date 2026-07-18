namespace NetDocu.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "NetDocu";
    public string Audience { get; set; } = "NetDocu";
    public string SigningKey { get; set; } = "development-only-signing-key-change-me-please";
    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 14;
}
