namespace VendorAudit.Api.Models;

public enum FindingSeverity
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum FindingStatus
{
    Open = 1,
    InProgress = 2,
    Closed = 3
}

public enum RiskRating
{
    Low = 1,
    Medium = 2,
    High = 3
}
