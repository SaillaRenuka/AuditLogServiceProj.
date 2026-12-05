namespace AuditLog.Domain.Entities;

public class AuditLog
{
    public AuditLog(
    string eventType,
    string actorId,
    string resourceType,
    string resourceId,
    string payload,
    DateTime timestamp,
    string previousHash)
    {
        EventType = eventType;
        ActorId = actorId;
        ResourceType = resourceType;
        ResourceId = resourceId;
        Payload = payload;
        Timestamp = timestamp;
        PreviousHash = previousHash;
    }
    public void SetCurrentHash(string currentHash)
    {
        CurrentHash = currentHash;
    }
    public long Id { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public string ActorId { get; private set; } = string.Empty;

    public string ResourceType { get; private set; } = string.Empty;

    public string ResourceId { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTime Timestamp { get; private set; }

    public string PreviousHash { get; private set; } = string.Empty;

    public string CurrentHash { get; private set; } = string.Empty;

    public bool IsArchived { get; private set; }

    public DateTime? ArchivedAt { get; private set; }

    public void Archive(DateTime archivedAt)
    {
        IsArchived = true;
        ArchivedAt = archivedAt;
    }

    public string PayloadHash { get; private set; } = string.Empty;

    public bool IsRedacted { get; private set; }

    public int GetByIdCallCount { get; private set; }

    public void Redact(string payloadHash)
    {
        PayloadHash = payloadHash;
        Payload = "[REDACTED]";
        IsRedacted = true;
    }

    public void SetPayloadHash(string payloadHash)
    {
        PayloadHash = payloadHash;
    }
}