using NetDocu.Domain.Common;

namespace NetDocu.Domain.Audit;

public sealed class AuditEvent : AuditableEntity
{
    private AuditEvent() { }

    public AuditEvent(Guid actorId, string action, string resourceType, Guid resourceId, string? detail, string? correlationId)
    {
        ActorId = actorId;
        Action = action;
        ResourceType = resourceType;
        ResourceId = resourceId;
        Detail = detail;
        CorrelationId = correlationId;
    }

    public Guid ActorId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string ResourceType { get; private set; } = string.Empty;
    public Guid ResourceId { get; private set; }
    public string? Detail { get; private set; }
    public string? CorrelationId { get; private set; }
}
