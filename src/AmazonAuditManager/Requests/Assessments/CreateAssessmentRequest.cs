using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Assessments;

/// <summary>
/// The inputs of the CreateAssessment operation.
/// </summary>
public sealed record CreateAssessmentRequest
{
    public AssessmentsRequest? Body { get; init; }
}
