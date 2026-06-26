using VendorAudit.Api.Models;

namespace VendorAudit.Api.Repositories;

public interface IVendorRepository
{
    Task<IReadOnlyList<Vendor>> GetVendorsAsync(CancellationToken cancellationToken = default);
    Task<Vendor?> GetVendorAsync(Guid vendorId, CancellationToken cancellationToken = default);
    Task<Vendor> AddVendorAsync(Vendor vendor, CancellationToken cancellationToken = default);
    Task<bool> UpdateVendorAsync(Vendor vendor, CancellationToken cancellationToken = default);
    Task<bool> DeleteVendorAsync(Guid vendorId, CancellationToken cancellationToken = default);

    Task<AuditFinding?> AddFindingAsync(Guid vendorId, AuditFinding finding, CancellationToken cancellationToken = default);
    Task<bool> UpdateFindingAsync(Guid vendorId, AuditFinding finding, CancellationToken cancellationToken = default);
    Task<bool> DeleteFindingAsync(Guid vendorId, Guid findingId, CancellationToken cancellationToken = default);
}
