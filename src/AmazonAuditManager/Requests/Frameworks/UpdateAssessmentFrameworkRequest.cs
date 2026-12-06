using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Frameworks;

/// <summary>
/// The inputs of the UpdateAssessmentFramework operation.
/// </summary>
public sealed record UpdateAssessmentFrameworkRequest
{
    /// <summary>
    /// The unique identifier for the framework.
    /// </summary>
    public required string FrameworkId { get; init; }

    public AssessmentFrameworksRequestUpdateAssessmentFramework? Body { get; init; }
}
