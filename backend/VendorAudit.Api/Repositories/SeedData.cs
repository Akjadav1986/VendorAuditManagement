using VendorAudit.Api.Models;

namespace VendorAudit.Api.Repositories;

public static class SeedData
{
    public static List<Vendor> CreateVendors()
    {
        var alpha = CreateVendor("Alpha Cloud Services", "Cloud Hosting", "Priya Shah");
        alpha.Findings.AddRange(new[]
        {
            Finding(alpha.Id, FindingSeverity.High, FindingStatus.Open, "Privileged admin accounts do not require MFA for console access.", -10),
            Finding(alpha.Id, FindingSeverity.Medium, FindingStatus.InProgress, "Backup restoration evidence is older than the required quarterly test window.", -38),
            Finding(alpha.Id, FindingSeverity.Low, FindingStatus.Closed, "Vendor security contact details were outdated in the audit questionnaire.", -75)
        });

        var bridge = CreateVendor("BridgePay Processing", "Payments", "Rahul Mehta");
        bridge.Findings.AddRange(new[]
        {
            Finding(bridge.Id, FindingSeverity.Critical, FindingStatus.Open, "Cardholder data retention policy is not enforced consistently across archive storage.", -5),
            Finding(bridge.Id, FindingSeverity.High, FindingStatus.Open, "Penetration test remediation evidence missing for two internet-facing services.", -18),
            Finding(bridge.Id, FindingSeverity.Medium, FindingStatus.Open, "Incident response notification SLA is documented but not tested.", -47)
        });

        var clear = CreateVendor("ClearDesk Support", "Customer Support", "Nisha Patel");
        clear.Findings.AddRange(new[]
        {
            Finding(clear.Id, FindingSeverity.Low, FindingStatus.Closed, "Annual policy acknowledgement evidence was submitted after the requested date.", -95),
            Finding(clear.Id, FindingSeverity.Medium, FindingStatus.Closed, "Sample access review had one terminated contractor account, now removed.", -61)
        });

        var data = CreateVendor("DataForge Analytics", "Data Analytics", "Amit Kumar");
        data.Findings.AddRange(new[]
        {
            Finding(data.Id, FindingSeverity.High, FindingStatus.InProgress, "Production dataset exports are encrypted but approval workflow evidence is incomplete.", -24),
            Finding(data.Id, FindingSeverity.Medium, FindingStatus.Open, "Data processing inventory does not include two newly onboarded data feeds.", -31),
            Finding(data.Id, FindingSeverity.Low, FindingStatus.Open, "Some data retention screenshots are not attached to the control record.", -12)
        });

        var eco = CreateVendor("EcoOffice Supplies", "Office Supplies", "Karan Joshi");
        eco.Findings.AddRange(new[]
        {
            Finding(eco.Id, FindingSeverity.Low, FindingStatus.Open, "Supplier code of conduct attestation is pending signature.", -20),
            Finding(eco.Id, FindingSeverity.Low, FindingStatus.Closed, "Insurance certificate copy was refreshed during audit follow-up.", -50)
        });

        return new List<Vendor> { alpha, bridge, clear, data, eco };
    }

    private static Vendor CreateVendor(string name, string category, string owner) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Category = category,
        Owner = owner,
        CreatedAtUtc = DateTime.UtcNow.AddDays(-120)
    };

    private static AuditFinding Finding(Guid vendorId, FindingSeverity severity, FindingStatus status, string notes, int daysAgo) => new()
    {
        Id = Guid.NewGuid(),
        VendorId = vendorId,
        Severity = severity,
        Status = status,
        Notes = notes,
        FindingDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(daysAgo))
    };
}
