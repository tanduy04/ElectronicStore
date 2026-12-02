using System;
using System.Collections.Generic;
using ElectronicStore.Api.Data.Enums;

namespace ElectronicStore.Api.Data;

public partial class Import
{
    public int ImportId { get; set; }

    public string ImportCode { get; set; } = null!;

    public int SupplierId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime ImportDate { get; set; }

    public ImportStatus? Status { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Note { get; set; }

    public PaymentStatus? PaymentStatus { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<ImportDetail> ImportDetails { get; set; } = new List<ImportDetail>();

    public virtual Supplier Supplier { get; set; } = null!;
}
