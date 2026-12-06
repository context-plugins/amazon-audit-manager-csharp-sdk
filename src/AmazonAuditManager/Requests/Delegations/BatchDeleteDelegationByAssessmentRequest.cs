using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Delegations;

/// <summary>
/// The inputs of the BatchDeleteDelegationByAssessment operation.
/// </summary>
public sealed record BatchDeleteDelegationByAssessmentRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsDelegationsRequestBatchDeleteDelegationByAssessment? Body { get; init; }
}
