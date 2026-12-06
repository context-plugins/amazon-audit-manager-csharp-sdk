namespace AmazonAuditManager.Requests.Frameworks;

/// <summary>
/// The inputs of the GetAssessmentFramework operation.
/// </summary>
public sealed record GetAssessmentFrameworkRequest
{
    /// <summary>
    /// The identifier for the framework.
    /// </summary>
    public required string FrameworkId { get; init; }
}
