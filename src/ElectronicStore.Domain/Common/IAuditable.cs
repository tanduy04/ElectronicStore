namespace ElectronicStore.Domain.Common;

/// <summary>Who created and last changed a record. Stamped by the persistence layer on save, in UTC.</summary>
public interface IAuditable
{
    DateTime CreatedAt { get; }

    int? CreatedBy { get; }

    DateTime? UpdatedAt { get; }

    int? UpdatedBy { get; }
}
