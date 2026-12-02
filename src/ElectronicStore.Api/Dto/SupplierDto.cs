namespace ElectronicStore.Api.Dto;

/// <summary>Form for creating or updating a supplier; validated by the use case.</summary>
public sealed class SupplierDto
{
    public string? SupplierName { get; set; }

    public string? SupplierPhone { get; set; }

    public string? SupplierAddress { get; set; }
}
