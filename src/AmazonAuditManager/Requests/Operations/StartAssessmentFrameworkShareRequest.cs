using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the StartAssessmentFrameworkShare operation.
/// </summary>
public sealed record StartAssessmentFrameworkShareRequest
{
    /// <summary>
    /// The unique identifier for the custom framework to be shared.
    /// </summary>
    public required string FrameworkId { get; init; }

    public AssessmentFrameworksShareRequestsRequest? Body { get; init; }
}
