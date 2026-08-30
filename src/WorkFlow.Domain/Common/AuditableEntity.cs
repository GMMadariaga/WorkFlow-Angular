namespace WorkFlow.Domain.Common;

/// <summary>
/// Adds audit fields (CreatedAt, UpdatedAt) to entities.
/// </summary>
public abstract class AuditableEntity<TId> : Entity<TId>
    where TId : notnull
{
    protected AuditableEntity(TId id) : base(id) { }

    // Required by EF Core
    protected AuditableEntity() { }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}
