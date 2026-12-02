namespace ElectronicStore.Domain.Common;

/// <summary>
/// Keeps a property (secrets such as password hashes) or a whole entity (short-lived data such
/// as cart lines and tokens) out of the audit log.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = true)]
public sealed class AuditIgnoreAttribute : Attribute;
