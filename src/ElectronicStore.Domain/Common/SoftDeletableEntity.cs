namespace ElectronicStore.Domain.Common;

public abstract class SoftDeletableEntity : AuditableEntity, ISoftDeletable
{
    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public int? DeletedBy { get; private set; }

    public void MarkDeleted(DateTime deletedAt, int? deletedBy)
    {
        IsDeleted = true;
        DeletedAt = deletedAt;
        DeletedBy = deletedBy;
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        DeletedBy = null;
    }
}
