using System;
using System.Collections.Generic;
using ElectronicStore.Api.Data.Enums;

namespace ElectronicStore.Api.Data;

public partial class Payment
{
    public int PaymentId { get; set; }

    public string? OrderCode { get; set; }

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public string Method { get; set; } = null!;

    public string? TransactionCode { get; set; }

    public DateTime? PaymentDate { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Order? OrderCodeNavigation { get; set; }
}
