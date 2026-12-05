using AuditLog.Application.Interfaces;
using AuditLog.Application.Services;
using AuditLog.Application.DTOs;
using AuditLogEntity = global::AuditLog.Domain.Entities.AuditLog;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;

namespace AuditLog.Tests;

public class AuditLogServiceTests
{
    [Fact]
    public async Task VerifyAsync_WhenThereAreNoRecords_ReturnsValid()
    {
        // Arrange
        var repository = new FakeAuditLogRepository(new List<AuditLogEntity>());
        var service = new AuditLogService(repository, null!, null!);

        // Act
        var result = await service.VerifyAsync();

        // Assert
        Assert.True(result.IsValid);
        Assert.Null(result.FailedRecordId);
        Assert.Null(result.ViolationType);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCalledTwice_UsesCachedRecord()
    {
        // Arrange
        var record = new AuditLogEntity(
            "AccountViewed",
            "user-1",
            "Account",
            "account-1",
            "test payload",
            DateTime.UtcNow,
            string.Empty);
        

    var repository = new FakeAuditLogRepository(new List<AuditLogEntity> { record });

        var services = new ServiceCollection();
        services.AddDistributedMemoryCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<IDistributedCache>();
        var service = new AuditLogService(repository, null!, cache);

        // Act
        var firstResult = await service.GetByIdAsync(record.Id);
        var secondResult = await service.GetByIdAsync(record.Id);

        // Assert
        Assert.NotNull(firstResult);
        Assert.NotNull(secondResult);
        Assert.Equal(firstResult.Id, secondResult.Id);
        Assert.Equal(1, repository.GetByIdCallCount);
    }

    private sealed class FakeAuditLogRepository : IAuditLogRepository
    {
        private readonly List<AuditLogEntity> _records;
        public int GetByIdCallCount { get; private set; }

        public FakeAuditLogRepository(List<AuditLogEntity> records)
        {
            _records = records;
        }

        public Task<List<AuditLogEntity>> GetAllForVerificationAsync()
            => Task.FromResult(_records);

        public Task<AuditLogEntity> AddAsync(AuditLogEntity auditLog)
            => throw new NotImplementedException();

        public Task<AuditLogEntity?> GetByIdAsync(long id)
        {
            GetByIdCallCount++;

            var record = _records.FirstOrDefault(record => record.Id == id);
            return Task.FromResult(record);
        }



        public Task<List<AuditLogEntity>> GetAllAsync(AuditLogQuery query)
            => throw new NotImplementedException();

        public Task<List<AuditLogEntity>> GetForExportAsync(AuditLogQuery query)
            => throw new NotImplementedException();

        public Task<AuditLogEntity?> GetLatestAsync()
            => throw new NotImplementedException();

        public Task<bool> ArchiveAsync(long id, DateTime archivedAt)
            => throw new NotImplementedException();

        public Task<bool> RedactAsync(long id, string payloadHash)
        {
            var record = _records.FirstOrDefault(record => record.Id == id);

            if (record == null)
                return Task.FromResult(false);

            record.Redact(payloadHash);
            return Task.FromResult(true);
        }

        public Task<int> ArchiveExpiredAsync(DateTime cutoff, DateTime archivedAt)
            => throw new NotImplementedException();

       


    }
   

    [Fact]
    public async Task VerifyAsync_WhenPreviousHashIsIncorrect_ReturnsPreviousHashMismatch()
    {
        // Arrange
        var record = new AuditLogEntity(
            "AccountViewed",
            "user-1",
            "Account",
            "account-1",
            "test payload",
            DateTime.UtcNow,
            "incorrect-previous-hash");

        var repository = new FakeAuditLogRepository(new List<AuditLogEntity> { record });
        var service = new AuditLogService(repository, null! , null!);

        // Act
        var result = await service.VerifyAsync();

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal("PreviousHashMismatch", result.ViolationType);
    }

    [Fact]
    public async Task VerifyAsync_WhenCurrentHashIsIncorrect_ReturnsCurrentHashMismatch()
    {
        // Arrange
        var record = new AuditLogEntity(
            "AccountViewed",
            "user-1",
            "Account",
            "account-1",
            "test payload",
            DateTime.UtcNow,
            string.Empty);

        record.SetCurrentHash("incorrect-current-hash");

        var repository = new FakeAuditLogRepository(
            new List<AuditLogEntity> { record });

        var service = new AuditLogService(repository, null!, null!);

        // Act
        var result = await service.VerifyAsync();

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal("CurrentHashMismatch", result.ViolationType);
    }

    [Fact]
    public async Task RedactAsync_RemovesCachedAuditLog()
    {
        // Arrange
        var record = new AuditLogEntity(
            "AccountViewed",
            "user-1",
            "Account",
            "account-1",
            "test payload",
            DateTime.UtcNow,
            string.Empty);

        var repository = new FakeAuditLogRepository(
            new List<AuditLogEntity> { record });

        var services = new ServiceCollection();
        services.AddDistributedMemoryCache();

        using var provider = services.BuildServiceProvider();
        var cache = provider.GetRequiredService<IDistributedCache>();

        var service = new AuditLogService(repository, null!, cache);

        // Act
        var firstResult = await service.GetByIdAsync(record.Id);
        await service.RedactAsync(record.Id);
        var secondResult = await service.GetByIdAsync(record.Id);

        // Assert
        Assert.NotNull(firstResult);
        Assert.NotNull(secondResult);
        Assert.True(secondResult.IsRedacted);
        Assert.Equal("[REDACTED]", secondResult.Payload);
    }
}