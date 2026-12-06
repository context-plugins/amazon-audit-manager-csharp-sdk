using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the ValidateAssessmentReportIntegrity operation.
/// </summary>
public sealed record ValidateAssessmentReportIntegrityRequest
{
    public AssessmentReportsIntegrityRequest? Body { get; init; }
}
