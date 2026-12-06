using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Requests.Frameworks;

/// <summary>
/// The inputs of the ListAssessmentFrameworks operation.
/// </summary>
public sealed record ListAssessmentFrameworksRequest
{
    /// <summary>
    /// The type of framework, such as a standard framework or a custom framework.
    /// </summary>
    public required FrameworkType FrameworkType { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
