namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the GetEvidenceFoldersByAssessmentControl2 operation.
/// </summary>
public sealed record GetEvidenceFoldersByAssessmentControl2Request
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

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
