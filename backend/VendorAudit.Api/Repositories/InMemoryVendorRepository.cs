using VendorAudit.Api.Models;

namespace VendorAudit.Api.Repositories;

public sealed class InMemoryVendorRepository : IVendorRepository
{
    private readonly List<Vendor> _vendors = SeedData.CreateVendors();
    private readonly object _lock = new();

    public Task<IReadOnlyList<Vendor>> GetVendorsAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<Vendor>>(_vendors.Select(CloneVendor).ToList());
        }
    }

    public Task<Vendor?> GetVendorAsync(Guid vendorId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var vendor = _vendors.FirstOrDefault(v => v.Id == vendorId);
            return Task.FromResult(vendor is null ? null : CloneVendor(vendor));
        }
    }

    public Task<Vendor> AddVendorAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            vendor.Id = vendor.Id == Guid.Empty ? Guid.NewGuid() : vendor.Id;
            vendor.CreatedAtUtc = DateTime.UtcNow;
            vendor.Findings ??= new List<AuditFinding>();
            _vendors.Add(CloneVendor(vendor));
            return Task.FromResult(CloneVendor(vendor));
        }
    }

    public Task<bool> UpdateVendorAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var existing = _vendors.FirstOrDefault(v => v.Id == vendor.Id);
            if (existing is null) return Task.FromResult(false);

            existing.Name = vendor.Name;
            existing.Category = vendor.Category;
            existing.Owner = vendor.Owner;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteVendorAsync(Guid vendorId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var vendor = _vendors.FirstOrDefault(v => v.Id == vendorId);
            if (vendor is null) return Task.FromResult(false);
            _vendors.Remove(vendor);
            return Task.FromResult(true);
        }
    }

    public Task<AuditFinding?> AddFindingAsync(Guid vendorId, AuditFinding finding, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var vendor = _vendors.FirstOrDefault(v => v.Id == vendorId);
            if (vendor is null) return Task.FromResult<AuditFinding?>(null);

            finding.Id = finding.Id == Guid.Empty ? Guid.NewGuid() : finding.Id;
            finding.VendorId = vendorId;
            vendor.Findings.Add(CloneFinding(finding));
            return Task.FromResult<AuditFinding?>(CloneFinding(finding));
        }
    }

    public Task<bool> UpdateFindingAsync(Guid vendorId, AuditFinding finding, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var vendor = _vendors.FirstOrDefault(v => v.Id == vendorId);
            var existing = vendor?.Findings.FirstOrDefault(f => f.Id == finding.Id);
            if (existing is null) return Task.FromResult(false);

            existing.Severity = finding.Severity;
            existing.Status = finding.Status;
            existing.Notes = finding.Notes;
            existing.FindingDate = finding.FindingDate;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteFindingAsync(Guid vendorId, Guid findingId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var vendor = _vendors.FirstOrDefault(v => v.Id == vendorId);
            var existing = vendor?.Findings.FirstOrDefault(f => f.Id == findingId);
            if (vendor is null || existing is null) return Task.FromResult(false);

            vendor.Findings.Remove(existing);
            return Task.FromResult(true);
        }
    }

    private static Vendor CloneVendor(Vendor vendor) => new()
    {
        Id = vendor.Id,
        Name = vendor.Name,
        Category = vendor.Category,
        Owner = vendor.Owner,
        CreatedAtUtc = vendor.CreatedAtUtc,
        Findings = vendor.Findings.Select(CloneFinding).ToList()
    };

    private static AuditFinding CloneFinding(AuditFinding finding) => new()
    {
        Id = finding.Id,
        VendorId = finding.VendorId,
        Severity = finding.Severity,
        Status = finding.Status,
        Notes = finding.Notes,
        FindingDate = finding.FindingDate
    };
}
