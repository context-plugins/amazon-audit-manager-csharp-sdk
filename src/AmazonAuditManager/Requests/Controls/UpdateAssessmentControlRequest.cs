using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Controls;

/// <summary>
/// The inputs of the UpdateAssessmentControl operation.
/// </summary>
public sealed record UpdateAssessmentControlRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    /// <summary>
    /// The unique identifier for the control set.
    /// </summary>
    public required string ControlSetId { get; init; }

    /// <summary>
    /// The unique identifier for the control.
    /// </summary>
    public required string ControlId { get; init; }

    public AssessmentsControlSetsControlsControlIdRequest? Body { get; init; }
}
