namespace AuditLog.Application.DTOs;

public class AuditLogExportBundle
{
    public DateTime ExportedAt { get; set; }
    public string VerificationAlgorithm { get; set; } = "SHA-256 hash chain";
    public List<AuditLogResponse> Records { get; set; } = new();

    public AuditLogVerificationResponse Verification { get; set; } = new();

    public List<AuditLogResponse> ChainRecords { get; set; } = new();
}