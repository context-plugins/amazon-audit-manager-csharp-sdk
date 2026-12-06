namespace AmazonAuditManager.Requests.Assessments;

/// <summary>
/// The inputs of the DeleteAssessment operation.
/// </summary>
public sealed record DeleteAssessmentRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }
}
