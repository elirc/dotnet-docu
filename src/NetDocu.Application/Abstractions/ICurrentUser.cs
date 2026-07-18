namespace NetDocu.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
    string? Email { get; }
    string? CorrelationId { get; }
}
