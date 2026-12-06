namespace AmazonAuditManager.Requests.EvidenceApi;

/// <summary>
/// The inputs of the GetEvidence operation.
/// </summary>
public sealed record GetEvidenceRequest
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
    /// The unique identifier for the folder that the evidence is stored in.
    /// </summary>
    public required string EvidenceFolderId { get; init; }

    /// <summary>
    /// The unique identifier for the evidence.
    /// </summary>
    public required string EvidenceId { get; init; }
}
