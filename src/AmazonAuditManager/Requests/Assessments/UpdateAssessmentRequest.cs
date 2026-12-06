using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Assessments;

/// <summary>
/// The inputs of the UpdateAssessment operation.
/// </summary>
public sealed record UpdateAssessmentRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsRequestUpdateAssessment? Body { get; init; }
}
