using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the BatchAssociateAssessmentReportEvidence operation.
/// </summary>
public sealed record BatchAssociateAssessmentReportEvidenceRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsBatchAssociateToAssessmentReportRequest? Body { get; init; }
}
