using System;
using System.Collections.Generic;
using ElectronicStore.Api.Data.Enums;

namespace ElectronicStore.Api.Data;

public partial class Order
{
    public string OrderCode { get; set; } = null!;

    public int CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; }

    public string PaymentMethod { get; set; } = null!;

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
