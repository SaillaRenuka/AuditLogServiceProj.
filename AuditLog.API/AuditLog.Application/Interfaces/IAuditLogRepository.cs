using AuditLogEntity = global::AuditLog.Domain.Entities.AuditLog;
using AuditLog.Application.DTOs;
namespace AuditLog.Application.Interfaces;

public interface IAuditLogRepository
{
    Task<AuditLogEntity> AddAsync(AuditLogEntity auditLog);

    Task<AuditLogEntity?> GetByIdAsync(long id);

    Task<List<AuditLogEntity>> GetAllAsync(AuditLogQuery query);

    Task<List<AuditLogEntity>> GetForExportAsync(AuditLogQuery query);

    Task<AuditLogEntity?> GetLatestAsync();

    Task<List<AuditLogEntity>> GetAllForVerificationAsync();

    Task<bool> ArchiveAsync(long id, DateTime archivedAt);

    Task<int> ArchiveExpiredAsync(DateTime cutoff, DateTime archivedAt);

    Task<bool> RedactAsync(long id, string payloadHash);
}