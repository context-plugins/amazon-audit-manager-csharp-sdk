namespace AmazonAuditManager.Requests.Reports;

/// <summary>
/// The inputs of the DeleteAssessmentReport operation.
/// </summary>
public sealed record DeleteAssessmentReportRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    /// <summary>
    /// The unique identifier for the assessment report.
    /// </summary>
    public required string AssessmentReportId { get; init; }
}
