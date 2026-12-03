using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

/// <summary>
/// A purchase of stock from a supplier. It starts pending and unpaid, is then delivered (stock goes up)
/// or cancelled, and a delivered import can be paid.
/// </summary>
public class Import : AuditableEntity
{
    private Import()
    {
    }

    public int ImportId { get; private set; }

    public string ImportCode { get; private set; } = null!;

    public int SupplierId { get; private set; }

    public int EmployeeId { get; private set; }

    public DateTime ImportDate { get; private set; }

    public ImportStatus? Status { get; private set; }

    public decimal TotalAmount { get; private set; }

    public string? Note { get; private set; }

    public PaymentStatus? PaymentStatus { get; private set; }

    public virtual Employee Employee { get; private set; } = null!;

    public virtual ICollection<ImportDetail> ImportDetails { get; private set; } = new List<ImportDetail>();

    public virtual Supplier Supplier { get; private set; } = null!;

    public bool IsPending => Status == ImportStatus.Pending;

    public bool CanBePaid => Status == ImportStatus.Delivered && PaymentStatus == Enums.PaymentStatus.UnPaid;

    public static Import Create(string importCode, int supplierId, int employeeId, DateTime importDate, string? note) => new()
    {
        ImportCode = Guard.NotBlank(importCode, nameof(importCode)),
        SupplierId = supplierId,
        EmployeeId = employeeId,
        ImportDate = importDate,
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
        Status = ImportStatus.Pending,
        PaymentStatus = Enums.PaymentStatus.UnPaid
    };

    /// <summary>Buys <paramref name="quantity"/> units at <paramref name="costPrice"/> each; a product appears once per import.</summary>
    public void AddLine(int productId, int quantity, decimal costPrice)
    {
        if (ImportDetails.Any(d => d.ProductId == productId))
            throw new InvalidOperationException($"Product {productId} is already in this import.");

        var line = ImportDetail.Create(productId, quantity, costPrice);
        ImportDetails.Add(line);
        TotalAmount += line.Quantity * line.CostPrice;
    }

    /// <summary>The goods arrived; the caller adds each line's quantity to stock.</summary>
    public void Deliver() => Finish(ImportStatus.Delivered);

    public void Cancel() => Finish(ImportStatus.Cancelled);

    public void MarkPaid()
    {
        if (!CanBePaid)
            throw new InvalidOperationException("Only a delivered, unpaid import can be paid.");

        PaymentStatus = Enums.PaymentStatus.Paid;
    }

    private void Finish(ImportStatus status)
    {
        if (!IsPending)
            throw new InvalidOperationException("Only a pending import can be delivered or cancelled.");

        Status = status;
    }
}
