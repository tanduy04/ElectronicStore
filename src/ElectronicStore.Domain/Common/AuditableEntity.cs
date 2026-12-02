namespace ElectronicStore.Domain.Common;

public abstract class AuditableEntity : IAuditable
{
    public DateTime CreatedAt { get; private set; }

    public int? CreatedBy { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public int? UpdatedBy { get; private set; }
}
