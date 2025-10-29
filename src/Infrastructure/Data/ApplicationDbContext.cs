using Microsoft.EntityFrameworkCore;
using EnterpriseBackend.Domain.Entities;
using EnterpriseBackend.Domain.Common;
using EnterpriseBackend.Infrastructure.Interceptors;

namespace EnterpriseBackend.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly AuditInterceptor _auditInterceptor;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, AuditInterceptor auditInterceptor)
        : base(options)
    {
        _auditInterceptor = auditInterceptor;
    }

    public DbSet<Todo> Todos { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_auditInterceptor);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure Todo entity
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            
            // Global query filter for soft delete
            entity.HasQueryFilter(x => !x.IsDeleted);
        });

        // Configure AuditLog entity
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.OperationType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Changes).IsRequired();
            entity.Property(e => e.Url).HasMaxLength(500);
            entity.Property(e => e.HttpMethod).HasMaxLength(10);
        });

        base.OnModelCreating(modelBuilder);
    }
}