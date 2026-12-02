namespace ElectronicStore.Domain.Common;

/// <summary>
/// A record that is hidden instead of removed. Business code still calls <c>Remove()</c>;
/// the persistence layer turns it into <see cref="MarkDeleted"/>.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; }

    DateTime? DeletedAt { get; }

    int? DeletedBy { get; }

    void MarkDeleted(DateTime deletedAt, int? deletedBy);

    void Restore();
}
