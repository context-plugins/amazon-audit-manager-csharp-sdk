namespace AmazonAuditManager.Requests.Delegations;

/// <summary>
/// The inputs of the GetDelegations operation.
/// </summary>
public sealed record GetDelegationsRequest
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
