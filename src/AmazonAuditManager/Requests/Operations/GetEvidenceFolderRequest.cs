namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the GetEvidenceFolder operation.
/// </summary>
public sealed record GetEvidenceFolderRequest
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
}
