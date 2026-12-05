using AuditLog.Application.Interfaces;
using AuditLog.Infrastructure.Persistence;
using AuditLogEntity = global::AuditLog.Domain.Entities.AuditLog;
using Microsoft.EntityFrameworkCore;
using AuditLog.Application.DTOs;
using System.Linq;

namespace AuditLog.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AuditLogDbContext _context;

    public AuditLogRepository(AuditLogDbContext context)
    {
        _context = context;
    }

    public async Task<AuditLogEntity> AddAsync(AuditLogEntity auditLog)
    {
        await _context.AuditLogs.AddAsync(auditLog);
        await _context.SaveChangesAsync();

        return auditLog;
    }

    public async Task<AuditLogEntity?> GetByIdAsync(long id)
    {
        return await _context.AuditLogs.FindAsync(id);
    }

    public async Task<List<AuditLogEntity>> GetAllAsync(AuditLogQuery query)
    {
        var auditLogs = _context.AuditLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.EventType))
            auditLogs = auditLogs.Where(a => a.EventType == query.EventType);

        if (!string.IsNullOrWhiteSpace(query.ActorId))
            auditLogs = auditLogs.Where(a => a.ActorId == query.ActorId);

        if (!string.IsNullOrWhiteSpace(query.ResourceType))
            auditLogs = auditLogs.Where(a => a.ResourceType == query.ResourceType);

        if (!string.IsNullOrWhiteSpace(query.ResourceId))
            auditLogs = auditLogs.Where(a => a.ResourceId == query.ResourceId);

        if (query.From.HasValue)
        {
            auditLogs = auditLogs.Where(a => a.Timestamp >= query.From.Value);
        }

        if (query.To.HasValue)
        {
            auditLogs = auditLogs.Where(a => a.Timestamp <= query.To.Value);
        }

        var pageNumber = Math.Max(query.PageNumber, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        return await auditLogs
            .OrderByDescending(a => a.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<AuditLogEntity>> GetForExportAsync(AuditLogQuery query)
    {
        var auditLogs = _context.AuditLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.EventType))
            auditLogs = auditLogs.Where(a => a.EventType == query.EventType);

        if (!string.IsNullOrWhiteSpace(query.ActorId))
            auditLogs = auditLogs.Where(a => a.ActorId == query.ActorId);

        if (!string.IsNullOrWhiteSpace(query.ResourceType))
            auditLogs = auditLogs.Where(a => a.ResourceType == query.ResourceType);

        if (!string.IsNullOrWhiteSpace(query.ResourceId))
            auditLogs = auditLogs.Where(a => a.ResourceId == query.ResourceId);

        if (query.From.HasValue)
            auditLogs = auditLogs.Where(a => a.Timestamp >= query.From.Value);

        if (query.To.HasValue)
            auditLogs = auditLogs.Where(a => a.Timestamp <= query.To.Value);

        return await auditLogs
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<AuditLogEntity?> GetLatestAsync()
    {
        return await _context.AuditLogs
            .OrderByDescending(a => a.Id)
            .FirstOrDefaultAsync();
    }
    public async Task<List<AuditLogEntity>> GetAllForVerificationAsync()
    {
        return await _context.AuditLogs
            .OrderBy(a => a.Id)
            .ToListAsync();
    }


    public async Task<bool> ArchiveAsync(long id, DateTime archivedAt)
    {
        var auditLog = await _context.AuditLogs.FindAsync(id);

        if (auditLog == null)
            return false;

        auditLog.Archive(archivedAt);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> ArchiveExpiredAsync(DateTime cutoff, DateTime archivedAt)
    {
        var expiredLogs = await _context.AuditLogs
            .Where(log => !log.IsArchived && log.Timestamp < cutoff)
            .ToListAsync();

        foreach (var log in expiredLogs)
        {
            log.Archive(archivedAt);
        }

        await _context.SaveChangesAsync();
        return expiredLogs.Count;
    }

    public async Task<bool> RedactAsync(long id, string payloadHash)
    {
        var auditLog = await _context.AuditLogs.FindAsync(id);

        if (auditLog == null)
            return false;

        auditLog.Redact(payloadHash);

        await _context.SaveChangesAsync();
        return true;
    }
}