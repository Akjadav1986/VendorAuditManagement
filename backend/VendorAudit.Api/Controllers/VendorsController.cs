using Microsoft.AspNetCore.Mvc;
using VendorAudit.Api.Dtos;
using VendorAudit.Api.Models;
using VendorAudit.Api.Repositories;
using VendorAudit.Api.Services;

namespace VendorAudit.Api.Controllers;

[ApiController]
[Route("api/vendors")]
public sealed class VendorsController : ControllerBase
{
    private readonly IVendorRepository _repository;
    private readonly IAiAuditAssistant _aiAssistant;

    public VendorsController(IVendorRepository repository, IAiAuditAssistant aiAssistant)
    {
        _repository = repository;
        _aiAssistant = aiAssistant;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendorListDto>>> GetVendors(CancellationToken cancellationToken)
    {
        var vendors = await _repository.GetVendorsAsync(cancellationToken);

        var response = vendors
            .OrderBy(v => v.Name)
            .Select(v => new VendorListDto(
                v.Id,
                v.Name,
                v.Category,
                v.Owner,
                v.Findings.Count,
                v.Findings.Count(f => f.Status != FindingStatus.Closed)))
            .ToList();

        return Ok(response);
    }

    [HttpGet("{vendorId:guid}")]
    public async Task<ActionResult<VendorDetailDto>> GetVendor(Guid vendorId, CancellationToken cancellationToken)
    {
        var vendor = await _repository.GetVendorAsync(vendorId, cancellationToken);
        if (vendor is null)
        {
            return NotFound(new { message = "Vendor was not found." });
        }

        return Ok(ToDetailDto(vendor));
    }

    [HttpPost]
    public async Task<ActionResult<VendorDetailDto>> CreateVendor(
        [FromBody] CreateVendorRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "Vendor name is required." });
        }

        var vendor = new Vendor
        {
            Name = request.Name.Trim(),
            Category = Normalize(request.Category),
            Owner = Normalize(request.Owner)
        };

        var created = await _repository.AddVendorAsync(vendor, cancellationToken);
        return CreatedAtAction(nameof(GetVendor), new { vendorId = created.Id }, ToDetailDto(created));
    }

    [HttpPut("{vendorId:guid}")]
    public async Task<IActionResult> UpdateVendor(
        Guid vendorId,
        [FromBody] UpdateVendorRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "Vendor name is required." });
        }

        var updated = await _repository.UpdateVendorAsync(new Vendor
        {
            Id = vendorId,
            Name = request.Name.Trim(),
            Category = Normalize(request.Category),
            Owner = Normalize(request.Owner)
        }, cancellationToken);

        return updated ? NoContent() : NotFound(new { message = "Vendor was not found." });
    }

    [HttpDelete("{vendorId:guid}")]
    public async Task<IActionResult> DeleteVendor(Guid vendorId, CancellationToken cancellationToken)
    {
        var deleted = await _repository.DeleteVendorAsync(vendorId, cancellationToken);
        return deleted ? NoContent() : NotFound(new { message = "Vendor was not found." });
    }

    [HttpGet("{vendorId:guid}/findings")]
    public async Task<ActionResult<IEnumerable<AuditFindingDto>>> GetFindings(
        Guid vendorId,
        CancellationToken cancellationToken)
    {
        var vendor = await _repository.GetVendorAsync(vendorId, cancellationToken);
        if (vendor is null)
        {
            return NotFound(new { message = "Vendor was not found." });
        }

        var findings = vendor.Findings
            .OrderByDescending(f => f.FindingDate)
            .Select(ToFindingDto)
            .ToList();

        return Ok(findings);
    }

    [HttpPost("{vendorId:guid}/findings")]
    public async Task<ActionResult<AuditFindingDto>> CreateFinding(
        Guid vendorId,
        [FromBody] CreateFindingRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Notes))
        {
            return BadRequest(new { message = "Finding notes are required." });
        }

        var finding = new AuditFinding
        {
            VendorId = vendorId,
            Severity = request.Severity,
            Status = request.Status,
            Notes = request.Notes.Trim(),
            FindingDate = request.FindingDate
        };

        var created = await _repository.AddFindingAsync(vendorId, finding, cancellationToken);
        if (created is null)
        {
            return NotFound(new { message = "Vendor was not found." });
        }

        return CreatedAtAction(
            nameof(GetFindings),
            new { vendorId },
            ToFindingDto(created));
    }

    [HttpPut("{vendorId:guid}/findings/{findingId:guid}")]
    public async Task<IActionResult> UpdateFinding(
        Guid vendorId,
        Guid findingId,
        [FromBody] UpdateFindingRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Notes))
        {
            return BadRequest(new { message = "Finding notes are required." });
        }

        var updated = await _repository.UpdateFindingAsync(vendorId, new AuditFinding
        {
            Id = findingId,
            VendorId = vendorId,
            Severity = request.Severity,
            Status = request.Status,
            Notes = request.Notes.Trim(),
            FindingDate = request.FindingDate
        }, cancellationToken);

        return updated ? NoContent() : NotFound(new { message = "Vendor or finding was not found." });
    }

    [HttpDelete("{vendorId:guid}/findings/{findingId:guid}")]
    public async Task<IActionResult> DeleteFinding(
        Guid vendorId,
        Guid findingId,
        CancellationToken cancellationToken)
    {
        var deleted = await _repository.DeleteFindingAsync(vendorId, findingId, cancellationToken);
        return deleted ? NoContent() : NotFound(new { message = "Vendor or finding was not found." });
    }

    [HttpPost("{vendorId:guid}/ai-summary")]
    public async Task<ActionResult<AiSummaryResponse>> GenerateAiSummary(
        Guid vendorId,
        CancellationToken cancellationToken)
    {
        var vendor = await _repository.GetVendorAsync(vendorId, cancellationToken);
        if (vendor is null)
        {
            return NotFound(new { message = "Vendor was not found." });
        }

        var summary = await _aiAssistant.SummarizeVendorRiskAsync(vendor, cancellationToken);
        return Ok(summary);
    }

    private static VendorDetailDto ToDetailDto(Vendor vendor) => new(
        vendor.Id,
        vendor.Name,
        vendor.Category,
        vendor.Owner,
        vendor.CreatedAtUtc,
        vendor.Findings.OrderByDescending(f => f.FindingDate).Select(ToFindingDto).ToList());

    private static AuditFindingDto ToFindingDto(AuditFinding finding) => new(
        finding.Id,
        finding.VendorId,
        finding.Severity,
        finding.Status,
        finding.Notes,
        finding.FindingDate);

    private static string Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
}
