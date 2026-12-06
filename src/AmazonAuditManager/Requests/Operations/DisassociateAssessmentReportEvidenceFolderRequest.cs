using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateAssessmentReportEvidenceFolder operation.
/// </summary>
public sealed record DisassociateAssessmentReportEvidenceFolderRequest
{
    /// <summary>
    /// The unique identifier for the assessment.
    /// </summary>
    public required string AssessmentId { get; init; }

    public AssessmentsDisassociateFromAssessmentReportRequest? Body { get; init; }
}
