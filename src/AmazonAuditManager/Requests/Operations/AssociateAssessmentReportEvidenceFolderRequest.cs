using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the AssociateAssessmentReportEvidenceFolder operation.
/// </summary>
public sealed record AssociateAssessmentReportEvidenceFolderRequest
{
    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsAssociateToAssessmentReportRequest? Body { get; init; }
}
