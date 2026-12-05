using AuditLog.Application.DTOs;

namespace AuditLog.Application.Interfaces;

public interface IAuditLogService
{
    Task<AuditLogResponse> CreateAsync(CreateAuditLogRequest request);

    Task<AuditLogResponse?> GetByIdAsync(long id);

    Task<List<AuditLogResponse>> GetAllAsync(AuditLogQuery query);

  
    Task<AuditLogExportBundle> ExportAsync(AuditLogQuery query);

    Task<AuditLogVerificationResponse> VerifyAsync();

    Task<bool> ArchiveAsync(long id, DateTime archivedAt);
    Task<int> ArchiveExpiredAsync();

    Task<bool> RedactAsync(long id);


}