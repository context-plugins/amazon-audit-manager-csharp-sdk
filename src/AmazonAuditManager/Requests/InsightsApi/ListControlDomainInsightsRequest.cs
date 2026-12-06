namespace AmazonAuditManager.Requests.InsightsApi;

/// <summary>
/// The inputs of the ListControlDomainInsights operation.
/// </summary>
public sealed record ListControlDomainInsightsRequest
{
    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
