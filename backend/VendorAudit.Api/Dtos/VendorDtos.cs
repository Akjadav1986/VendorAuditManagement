using VendorAudit.Api.Models;

namespace VendorAudit.Api.Dtos;

public sealed record VendorListDto(
    Guid Id,
    string Name,
    string Category,
    string Owner,
    int FindingCount,
    int OpenFindingCount);

public sealed record VendorDetailDto(
    Guid Id,
    string Name,
    string Category,
    string Owner,
    DateTime CreatedAtUtc,
    IReadOnlyList<AuditFindingDto> Findings);

public sealed record CreateVendorRequest(string Name, string Category, string Owner);
public sealed record UpdateVendorRequest(string Name, string Category, string Owner);

public sealed record AuditFindingDto(
    Guid Id,
    Guid VendorId,
    FindingSeverity Severity,
    FindingStatus Status,
    string Notes,
    DateOnly FindingDate);

public sealed record CreateFindingRequest(
    FindingSeverity Severity,
    FindingStatus Status,
    string Notes,
    DateOnly FindingDate);

public sealed record UpdateFindingRequest(
    FindingSeverity Severity,
    FindingStatus Status,
    string Notes,
    DateOnly FindingDate);

public sealed record AiSummaryResponse(
    Guid VendorId,
    string VendorName,
    RiskRating SuggestedRiskRating,
    string Summary,
    string Reasoning,
    IReadOnlyList<string> KeyFindings,
    IReadOnlyList<string> RecommendedActions);
