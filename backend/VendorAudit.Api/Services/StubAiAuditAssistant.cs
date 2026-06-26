using VendorAudit.Api.Dtos;
using VendorAudit.Api.Models;

namespace VendorAudit.Api.Services;

public sealed class StubAiAuditAssistant : IAiAuditAssistant
{
    public Task<AiSummaryResponse> SummarizeVendorRiskAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        var findings = vendor.Findings.OrderByDescending(f => f.FindingDate).ToList();
        var openFindings = findings.Where(f => f.Status != FindingStatus.Closed).ToList();
        var highOrCriticalOpen = openFindings.Count(f => f.Severity is FindingSeverity.High or FindingSeverity.Critical);
        var score = findings.Sum(CalculateWeightedScore);
        var rating = DetermineRiskRating(score, highOrCriticalOpen);

        var severitySummary = string.Join(", ", findings
            .GroupBy(f => f.Severity)
            .OrderByDescending(g => g.Key)
            .Select(g => $"{g.Count()} {g.Key}"));

        var statusSummary = string.Join(", ", findings
            .GroupBy(f => f.Status)
            .OrderBy(g => g.Key)
            .Select(g => $"{g.Count()} {g.Key}"));

        var keyFindings = findings
            .OrderByDescending(f => f.Severity)
            .ThenBy(f => f.Status == FindingStatus.Closed)
            .ThenByDescending(f => f.FindingDate)
            .Take(5)
            .Select(f => $"{f.Severity} / {f.Status}: {f.Notes} ({f.FindingDate:yyyy-MM-dd})")
            .ToList();

        var recommendations = BuildRecommendations(rating, openFindings, highOrCriticalOpen);

        var summary = findings.Count == 0
            ? $"{vendor.Name} has no recorded audit findings. Current suggested risk is Low until new evidence is added."
            : $"{vendor.Name} has {findings.Count} recorded audit finding(s): {severitySummary}. Current status mix is {statusSummary}. {openFindings.Count} finding(s) remain open or in progress.";

        var reasoning = rating switch
        {
            RiskRating.High => $"High risk because the weighted risk score is {score:0.0} and there are {highOrCriticalOpen} open High/Critical finding(s). Immediate remediation tracking is required.",
            RiskRating.Medium => $"Medium risk because the weighted risk score is {score:0.0}. Findings exist but the number of open High/Critical items is limited.",
            _ => $"Low risk because the weighted risk score is {score:0.0}, and there are no unresolved High/Critical findings driving escalation."
        };

        return Task.FromResult(new AiSummaryResponse(
            vendor.Id,
            vendor.Name,
            rating,
            summary,
            reasoning,
            keyFindings,
            recommendations));
    }

    private static decimal CalculateWeightedScore(AuditFinding finding)
    {
        var severityScore = finding.Severity switch
        {
            FindingSeverity.Critical => 5.0m,
            FindingSeverity.High => 4.0m,
            FindingSeverity.Medium => 2.0m,
            FindingSeverity.Low => 1.0m,
            _ => 0m
        };

        var statusMultiplier = finding.Status switch
        {
            FindingStatus.Open => 1.0m,
            FindingStatus.InProgress => 0.7m,
            FindingStatus.Closed => 0.2m,
            _ => 1.0m
        };

        var ageBonus = finding.Status != FindingStatus.Closed && finding.FindingDate < DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-45))
            ? 0.5m
            : 0m;

        return severityScore * statusMultiplier + ageBonus;
    }

    private static RiskRating DetermineRiskRating(decimal score, int highOrCriticalOpen)
    {
        if (highOrCriticalOpen >= 2 || score >= 9.0m) return RiskRating.High;
        if (highOrCriticalOpen == 1 || score >= 4.5m) return RiskRating.Medium;
        return RiskRating.Low;
    }

    private static IReadOnlyList<string> BuildRecommendations(RiskRating rating, List<AuditFinding> openFindings, int highOrCriticalOpen)
    {
        var actions = new List<string>();

        if (rating == RiskRating.High)
        {
            actions.Add("Schedule weekly remediation review until High/Critical items are closed.");
            actions.Add("Request evidence for each open High/Critical finding before approving vendor renewal.");
        }
        else if (rating == RiskRating.Medium)
        {
            actions.Add("Track open findings with due dates and owner confirmation.");
            actions.Add("Re-run risk assessment after remediation evidence is uploaded.");
        }
        else
        {
            actions.Add("Continue normal monitoring and verify controls during the next audit cycle.");
        }

        if (openFindings.Any(f => f.FindingDate < DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-45))))
        {
            actions.Add("Escalate findings older than 45 days because stale items increase vendor risk.");
        }

        if (highOrCriticalOpen > 0)
        {
            actions.Add("Prioritize High/Critical findings before lower severity observations.");
        }

        return actions.Distinct().ToList();
    }
}
