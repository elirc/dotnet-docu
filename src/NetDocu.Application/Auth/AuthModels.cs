namespace NetDocu.Application.Auth;

public sealed record UserDto(Guid Id, string Name, string Email);

public sealed record AuthResponse(string Token, string RefreshToken, UserDto User);
