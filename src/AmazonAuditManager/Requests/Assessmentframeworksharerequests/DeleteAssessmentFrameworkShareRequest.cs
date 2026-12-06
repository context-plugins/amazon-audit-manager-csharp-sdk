using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Requests.Assessmentframeworksharerequests;

/// <summary>
/// The inputs of the DeleteAssessmentFrameworkShare operation.
/// </summary>
public sealed record DeleteAssessmentFrameworkShareRequest
{
    /// <summary>
    /// The unique identifier for the share request to be deleted.
    /// </summary>
    public required string RequestId { get; init; }

    /// <summary>
    /// Specifies whether the share request is a sent request or a received request.
    /// </summary>
    public required RequestType RequestType { get; init; }
}
