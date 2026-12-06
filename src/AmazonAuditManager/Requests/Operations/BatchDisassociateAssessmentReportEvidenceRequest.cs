using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the BatchDisassociateAssessmentReportEvidence operation.
/// </summary>
public sealed record BatchDisassociateAssessmentReportEvidenceRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsBatchDisassociateFromAssessmentReportRequest? Body { get; init; }
}
