using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Frameworks;

/// <summary>
/// The inputs of the CreateAssessmentFramework operation.
/// </summary>
public sealed record CreateAssessmentFrameworkRequest
{
    public AssessmentFrameworksRequest? Body { get; init; }
}
