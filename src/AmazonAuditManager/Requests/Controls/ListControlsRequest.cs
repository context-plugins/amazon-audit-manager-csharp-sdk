using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Requests.Controls;

/// <summary>
/// The inputs of the ListControls operation.
/// </summary>
public sealed record ListControlsRequest
{
    /// <summary>
    /// A filter that narrows the list of controls to a specific type.
    /// </summary>
    public required ControlType ControlType { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results on a page or for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A filter that narrows the list of controls to a specific resource from the Amazon Web Services Control Catalog. To use this parameter, specify the ARN of the Control Catalog resource. You can specify either a control domain, a control objective, or a common control. For information about how to find the ARNs for these resources, see ListDomains , ListObjectives , and ListCommonControls . You can only filter by one Control Catalog resource at a time. Specifying multiple resource ARNs isn’t currently supported. If you want to filter by more than one ARN, we recommend that you run the ListControl
    /// </summary>
    public string? ControlCatalogId { get; init; }
}
