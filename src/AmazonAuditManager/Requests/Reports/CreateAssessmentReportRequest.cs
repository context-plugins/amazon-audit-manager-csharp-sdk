using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Reports;

/// <summary>
/// The inputs of the CreateAssessmentReport operation.
/// </summary>
public sealed record CreateAssessmentReportRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsReportsRequest? Body { get; init; }
}
