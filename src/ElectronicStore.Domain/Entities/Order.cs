using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

public class Order : AuditableEntity
{
    public string OrderCode { get; set; } = null!;

    public int CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string ShippingAddress { get; set; } = null!;

    public decimal? DiscountPoint { get; set; }

    public bool? UsePoint { get; set; }

    public string? Note { get; set; }

    public decimal? DiscountVoucher { get; set; }

    public string? VoucherCode { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
