using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Delegations;

/// <summary>
/// The inputs of the BatchCreateDelegationByAssessment operation.
/// </summary>
public sealed record BatchCreateDelegationByAssessmentRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsDelegationsRequest? Body { get; init; }
}
