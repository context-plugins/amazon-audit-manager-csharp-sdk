namespace AmazonAuditManager.Requests.InsightsApi;

/// <summary>
/// The inputs of the ListControlDomainInsightsByAssessment operation.
/// </summary>
public sealed record ListControlDomainInsightsByAssessmentRequest
{
    /// <summary>
    /// The unique identifier for the active assessment.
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
