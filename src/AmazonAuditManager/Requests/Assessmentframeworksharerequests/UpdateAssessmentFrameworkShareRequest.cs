using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Assessmentframeworksharerequests;

/// <summary>
/// The inputs of the UpdateAssessmentFrameworkShare operation.
/// </summary>
public sealed record UpdateAssessmentFrameworkShareRequest
{
    /// <summary>
    /// The unique identifier for the share request.
    /// </summary>
    public required string RequestId { get; init; }

    public AssessmentFrameworkShareRequestsRequest? Body { get; init; }
}
