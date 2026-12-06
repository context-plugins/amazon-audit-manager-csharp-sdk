namespace AmazonAuditManager.Requests.InsightsApi;

/// <summary>
/// The inputs of the ListAssessmentControlInsightsByControlDomain operation.
/// </summary>
public sealed record ListAssessmentControlInsightsByControlDomainRequest
{
    /// <summary>
    /// The unique identifier for the control domain. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference.
    /// </summary>
    public required string ControlDomainId { get; init; }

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
