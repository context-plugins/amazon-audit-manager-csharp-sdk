using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.EvidenceApi;

/// <summary>
/// The inputs of the BatchImportEvidenceToAssessmentControl operation.
/// </summary>
public sealed record BatchImportEvidenceToAssessmentControlRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    /// <summary>
    /// The identifier for the control set.
    /// </summary>
    public required string ControlSetId { get; init; }

    /// <summary>
    /// The identifier for the control.
    /// </summary>
    public required string ControlId { get; init; }

    public AssessmentsControlSetsControlsControlIdEvidenceRequest? Body { get; init; }
}
