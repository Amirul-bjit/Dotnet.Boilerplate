using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using EnterpriseBackend.Domain.Entities;
using EnterpriseBackend.Domain.Common;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace EnterpriseBackend.Infrastructure.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditInterceptor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ProcessAuditChanges(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, 
        InterceptionResult<int> result, 
        CancellationToken cancellationToken = default)
    {
        ProcessAuditChanges(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ProcessAuditChanges(DbContext? context)
    {
        if (context == null) return;

        var userId = GetCurrentUserId();
        var httpContext = _httpContextAccessor.HttpContext;
        
        var entries = context.ChangeTracker.Entries<AuditableEntity>();
        var auditLogs = new List<AuditLog>();

        foreach (var entry in entries)
        {
            var now = DateTime.UtcNow;

            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedBy = userId ?? Guid.Empty;
                    entry.Entity.CreatedAt = now;
                    
                    auditLogs.Add(new AuditLog
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        EntityName = entry.Entity.GetType().Name,
                        OperationType = "INSERT",
                        Changes = JsonConvert.SerializeObject(entry.Entity),
                        Url = httpContext?.Request?.Path,
                        HttpMethod = httpContext?.Request?.Method,
                        StatusCode = httpContext?.Response?.StatusCode,
                        CreatedAt = now
                    });
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedBy = userId;
                    entry.Entity.UpdatedAt = now;

                    var changes = new Dictionary<string, object>();
                    foreach (var property in entry.Properties)
                    {
                        if (property.IsModified && property.OriginalValue?.ToString() != property.CurrentValue?.ToString())
                        {
                            changes[property.Metadata.Name] = new
                            {
                                Original = property.OriginalValue,
                                Current = property.CurrentValue
                            };
                        }
                    }

                    if (changes.Any())
                    {
                        auditLogs.Add(new AuditLog
                        {
                            Id = Guid.NewGuid(),
                            UserId = userId,
                            EntityName = entry.Entity.GetType().Name,
                            OperationType = "UPDATE",
                            Changes = JsonConvert.SerializeObject(changes),
                            Url = httpContext?.Request?.Path,
                            HttpMethod = httpContext?.Request?.Method,
                            StatusCode = httpContext?.Response?.StatusCode,
                            CreatedAt = now
                        });
                    }
                    break;

                case EntityState.Deleted:
                    // For soft delete
                    if (!entry.Entity.IsDeleted)
                    {
                        entry.State = EntityState.Modified;
                        entry.Entity.DeletedBy = userId;
                        entry.Entity.DeletedAt = now;

                        auditLogs.Add(new AuditLog
                        {
                            Id = Guid.NewGuid(),
                            UserId = userId,
                            EntityName = entry.Entity.GetType().Name,
                            OperationType = "DELETE",
                            Changes = JsonConvert.SerializeObject(new { DeletedAt = now, DeletedBy = userId }),
                            Url = httpContext?.Request?.Path,
                            HttpMethod = httpContext?.Request?.Method,
                            StatusCode = httpContext?.Response?.StatusCode,
                            CreatedAt = now
                        });
                    }
                    break;
            }
        }

        if (auditLogs.Any())
        {
            context.Set<AuditLog>().AddRange(auditLogs);
        }
    }

    private Guid? GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.Items.ContainsKey("UserId") == true)
        {
            if (Guid.TryParse(httpContext.Items["UserId"]?.ToString(), out var userId))
            {
                return userId;
            }
        }
        return null;
    }
}