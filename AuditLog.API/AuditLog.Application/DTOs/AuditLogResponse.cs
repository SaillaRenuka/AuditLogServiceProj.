namespace AuditLog.Application.DTOs;

public class AuditLogResponse
{
    public long Id { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string ActorId { get; set; } = string.Empty;

    public string ResourceType { get; set; } = string.Empty;

    public string ResourceId { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    public string PreviousHash { get; set; } = string.Empty;

    public string CurrentHash { get; set; } = string.Empty;

    public bool IsArchived { get; set; }
    public DateTime? ArchivedAt { get; set; }

    public bool IsRedacted { get; set; }

    public string? PayloadHash { get; set; }

}