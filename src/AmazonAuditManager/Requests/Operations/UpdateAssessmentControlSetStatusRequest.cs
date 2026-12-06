using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAssessmentControlSetStatus operation.
/// </summary>
public sealed record UpdateAssessmentControlSetStatusRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    /// <summary>
    /// The unique identifier for the control set.
    /// </summary>
    public required string ControlSetId { get; init; }

    public AssessmentsControlSetsStatusRequest? Body { get; init; }
}
