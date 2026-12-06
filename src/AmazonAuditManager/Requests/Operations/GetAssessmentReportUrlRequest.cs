namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the GetAssessmentReportUrl operation.
/// </summary>
public sealed record GetAssessmentReportUrlRequest
{
    /// <summary>
    /// The unique identifier for the assessment report.
    /// </summary>
    public required string AssessmentReportId { get; init; }

    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }
}
