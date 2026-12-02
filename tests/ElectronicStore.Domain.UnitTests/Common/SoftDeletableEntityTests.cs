using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Domain.UnitTests.Common;

public class SoftDeletableEntityTests
{
    private static readonly DateTime DeletedAt = new(2026, 12, 2, 9, 30, 0);

    [Fact]
    public void Marking_deleted_records_when_and_by_whom()
    {
        var brand = Brand.Create("Sony", isActive: true);

        brand.MarkDeleted(DeletedAt, deletedBy: 7);

        Assert.True(brand.IsDeleted);
        Assert.Equal(DeletedAt, brand.DeletedAt);
        Assert.Equal(7, brand.DeletedBy);
    }

    [Fact]
    public void Restoring_clears_the_deletion()
    {
        var brand = Brand.Create("Sony", isActive: true);
        brand.MarkDeleted(DeletedAt, deletedBy: 7);

        brand.Restore();

        Assert.False(brand.IsDeleted);
        Assert.Null(brand.DeletedAt);
        Assert.Null(brand.DeletedBy);
    }
}
