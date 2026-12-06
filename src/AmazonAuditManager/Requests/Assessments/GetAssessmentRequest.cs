namespace AmazonAuditManager.Requests.Assessments;

/// <summary>
/// The inputs of the GetAssessment operation.
/// </summary>
public sealed record GetAssessmentRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }
}
