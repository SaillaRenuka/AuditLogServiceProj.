namespace AuditLog.Application.DTOs;

public class AuditLogVerificationResponse
{
    public bool IsValid { get; set; }
    public long? FailedRecordId { get; set; }
    public string? ViolationType { get; set; }
}