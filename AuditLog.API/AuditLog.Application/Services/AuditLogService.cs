using AuditLog.Application.DTOs;
using AuditLog.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AuditLogEntity = global::AuditLog.Domain.Entities.AuditLog;

namespace AuditLog.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly IDistributedCache _cache;
    public AuditLogService(
    IAuditLogRepository repository,
    IConfiguration configuration,
    IDistributedCache cache)
    {
        _repository = repository;
        _configuration = configuration;
        _cache = cache;
    }

    public async Task<AuditLogResponse> CreateAsync(
    CreateAuditLogRequest request)
    {
        // Get the latest saved audit log
        var latest = await _repository.GetLatestAsync();

        // First event has no previous hash
        var previousHash = latest?.CurrentHash ?? string.Empty;

        var auditLog = new AuditLogEntity(
            request.EventType,
            request.ActorId,
            request.ResourceType,
            request.ResourceId,
            request.Payload,
            DateTime.UtcNow,
            previousHash);

        var payloadHash = ComputePayloadHash(request.Payload);
        auditLog.SetPayloadHash(payloadHash);

        // Calculate and assign this event's hash
        var currentHash = ComputeHash(auditLog);
        auditLog.SetCurrentHash(currentHash);

        var created = await _repository.AddAsync(auditLog);

        return MapToResponse(created);
    }

    private static string ComputeHash(AuditLogEntity auditLog)
    {
        var timestampUtc = DateTime.SpecifyKind(auditLog.Timestamp, DateTimeKind.Utc);
        var data = $"{auditLog.PreviousHash}|{auditLog.EventType}|{auditLog.ActorId}|" +
           $"{auditLog.ResourceType}|{auditLog.ResourceId}|" +
$"{(string.IsNullOrEmpty(auditLog.PayloadHash) ? auditLog.Payload : auditLog.PayloadHash)}|" +
           $"{timestampUtc:O}";

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexString(bytes);
    }

    public async Task<AuditLogResponse?> GetByIdAsync(long id)
    {
        var cacheKey = $"audit-log:{id}";

        // 1. Check Redis first
        var cachedData = await _cache.GetStringAsync(cacheKey);

        if (cachedData != null)
        {
            return JsonSerializer.Deserialize<AuditLogResponse>(cachedData);
        }

        // 2. If not in Redis, get the record from the database
        var auditLog = await _repository.GetByIdAsync(id);

        if (auditLog == null)
        {
            return null;
        }

        var response = MapToResponse(auditLog);

        // 3. Save the result in Redis for 2 minutes
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
        };

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(response),
            options);

        return response;
    }

    

    public async Task<List<AuditLogResponse>> GetAllAsync(AuditLogQuery query)
    {
        var auditLogs = await _repository.GetAllAsync(query);

        return auditLogs.Select(MapToResponse).ToList();
    }


    public async Task<AuditLogExportBundle> ExportAsync(AuditLogQuery query)
    {
        var auditLogs = await _repository.GetForExportAsync(query);
        var chainLogs = await _repository.GetAllForVerificationAsync();
        var verification = await VerifyAsync();

        return new AuditLogExportBundle
        {
            ExportedAt = DateTime.UtcNow,
            Records = auditLogs.Select(MapToResponse).ToList(),
            ChainRecords = chainLogs.Select(MapToResponse).ToList(),
            Verification = verification
        };
    }
    private static AuditLogResponse MapToResponse(AuditLogEntity auditLog)
    {
        return new AuditLogResponse
        {
            Id = auditLog.Id,
            EventType = auditLog.EventType,
            ActorId = auditLog.ActorId,
            ResourceType = auditLog.ResourceType,
            ResourceId = auditLog.ResourceId,
            Payload = auditLog.Payload,
            Timestamp = auditLog.Timestamp,
            PreviousHash = auditLog.PreviousHash,
            CurrentHash = auditLog.CurrentHash ,
            IsArchived = auditLog.IsArchived,
            ArchivedAt = auditLog.ArchivedAt,
            IsRedacted = auditLog.IsRedacted,
            PayloadHash = auditLog.PayloadHash,
        };
    }

    public async Task<AuditLogVerificationResponse> VerifyAsync()
    {
        var auditLogs = await _repository.GetAllForVerificationAsync();
        var orderedLogs = auditLogs.OrderBy(a => a.Id).ToList();

        string expectedPreviousHash = string.Empty;

        foreach (var auditLog in orderedLogs)
        {
            if (auditLog.PreviousHash != expectedPreviousHash)
            {
                return new AuditLogVerificationResponse
                {
                    IsValid = false,
                    FailedRecordId = auditLog.Id,
                    ViolationType = "PreviousHashMismatch"
                };
            }

            var calculatedHash = ComputeHash(auditLog);

            if (auditLog.CurrentHash != calculatedHash)
            {
                return new AuditLogVerificationResponse
                {
                    IsValid = false,
                    FailedRecordId = auditLog.Id,
                    ViolationType = "CurrentHashMismatch"
                };
            }

            expectedPreviousHash = auditLog.CurrentHash;
        }

        return new AuditLogVerificationResponse
        {
            IsValid = true
        };
    }

    public async Task<bool> ArchiveAsync(long id, DateTime archivedAt)
    {
        var isArchived = await _repository.ArchiveAsync(id, archivedAt);

        if (isArchived)
        {
            await _cache.RemoveAsync($"audit-log:{id}");
        }

        return isArchived;
    }

    public async Task<int> ArchiveExpiredAsync()
    {
        var retentionDays = _configuration.GetValue<int>("AuditRetention:RetentionDays");
        var now = DateTime.UtcNow;
        var cutoff = now.AddDays(-retentionDays);

        return await _repository.ArchiveExpiredAsync(cutoff, now);
    }

    private static string ComputePayloadHash(string payload)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(bytes);
    }


    public async Task<bool> RedactAsync(long id)
    {
        var auditLog = await _repository.GetByIdAsync(id);

        if (auditLog == null)
            return false;

        if (auditLog.IsRedacted)
            return true;

        var payloadHash = ComputePayloadHash(auditLog.Payload);

        var isRedacted = await _repository.RedactAsync(id, payloadHash);

        if (isRedacted)
        {
            await _cache.RemoveAsync($"audit-log:{id}");
        }

        return isRedacted;
    }

}