using VendorAudit.Api.Dtos;
using VendorAudit.Api.Models;

namespace VendorAudit.Api.Services;

public interface IAiAuditAssistant
{
    Task<AiSummaryResponse> SummarizeVendorRiskAsync(Vendor vendor, CancellationToken cancellationToken = default);
}
