using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Requests.Assessments;

/// <summary>
/// The inputs of the ListAssessments operation.
/// </summary>
public sealed record ListAssessmentsRequest
{
    /// <summary>
    /// The current status of the assessment.
    /// </summary>
    public StatusListAssessments? Status { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Represents the maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
