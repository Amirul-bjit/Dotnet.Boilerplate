using EnterpriseBackend.Domain.Common;

namespace EnterpriseBackend.Domain.Entities;

public class Todo : AuditableEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
}