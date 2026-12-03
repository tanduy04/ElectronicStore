using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class ImportTests
{
    private static Import NewImport() => Import.Create("011220261001", supplierId: 1, employeeId: 1, DateTime.Now, " Restock ");

    [Fact]
    public void A_new_import_is_pending_unpaid_and_totals_its_lines()
    {
        var import = NewImport();

        import.AddLine(productId: 1, quantity: 3, costPrice: 100_000);
        import.AddLine(productId: 2, quantity: 2, costPrice: 50_000);

        Assert.Equal((ImportStatus.Pending, PaymentStatus.UnPaid), (import.Status, import.PaymentStatus));
        Assert.Equal(400_000, import.TotalAmount);
        Assert.Equal("Restock", import.Note);
        Assert.Throws<InvalidOperationException>(() => import.AddLine(1, 1, 100_000));
    }

    [Fact]
    public void Only_a_pending_import_finishes_and_only_a_delivered_one_is_paid()
    {
        var import = NewImport();
        Assert.Throws<InvalidOperationException>(import.MarkPaid);

        import.Deliver();
        import.MarkPaid();

        Assert.Equal((ImportStatus.Delivered, PaymentStatus.Paid), (import.Status, import.PaymentStatus));
        Assert.Throws<InvalidOperationException>(import.Cancel);
        Assert.Throws<InvalidOperationException>(import.MarkPaid);
    }
}
