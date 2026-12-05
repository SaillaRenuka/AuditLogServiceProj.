using AuditLogEntity = global::AuditLog.Domain.Entities.AuditLog;
using Microsoft.EntityFrameworkCore;

namespace AuditLog.Infrastructure.Persistence;

public class AuditLogDbContext : DbContext
{
    public AuditLogDbContext(DbContextOptions<AuditLogDbContext> options)
        : base(options)
    {
    }

    public DbSet<AuditLogEntity> AuditLogs { get; set; }
}