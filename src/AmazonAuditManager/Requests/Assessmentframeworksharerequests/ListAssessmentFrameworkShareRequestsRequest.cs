using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Requests.Assessmentframeworksharerequests;

/// <summary>
/// The inputs of the ListAssessmentFrameworkShareRequests operation.
/// </summary>
public sealed record ListAssessmentFrameworkShareRequestsRequest
{
    /// <summary>
    /// Specifies whether the share request is a sent request or a received request.
    /// </summary>
    public required RequestType RequestType { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
