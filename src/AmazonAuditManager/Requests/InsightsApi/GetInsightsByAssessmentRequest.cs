namespace AmazonAuditManager.Requests.InsightsApi;

/// <summary>
/// The inputs of the GetInsightsByAssessment operation.
/// </summary>
public sealed record GetInsightsByAssessmentRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }
}
