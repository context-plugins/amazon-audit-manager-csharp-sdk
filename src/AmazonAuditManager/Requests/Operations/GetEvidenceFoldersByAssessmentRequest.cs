namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the GetEvidenceFoldersByAssessment operation.
/// </summary>
public sealed record GetEvidenceFoldersByAssessmentRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
