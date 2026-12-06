using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Assessments;

/// <summary>
/// The inputs of the UpdateAssessmentStatus operation.
/// </summary>
public sealed record UpdateAssessmentStatusRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsStatusRequest? Body { get; init; }
}
