namespace AmazonAuditManager.Requests.EvidenceApi;

/// <summary>
/// The inputs of the GetEvidenceByEvidenceFolder operation.
/// </summary>
public sealed record GetEvidenceByEvidenceFolderRequest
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
    /// The unique identifier for the folder that the evidence is stored in.
    /// </summary>
    public required string EvidenceFolderId { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
