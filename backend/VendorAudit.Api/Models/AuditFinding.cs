namespace VendorAudit.Api.Models;

public sealed class AuditFinding
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VendorId { get; set; }
    public FindingSeverity Severity { get; set; }
    public FindingStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateOnly FindingDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
}
