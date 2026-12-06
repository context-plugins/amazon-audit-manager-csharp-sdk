namespace AmazonAuditManager.Requests.Frameworks;

/// <summary>
/// The inputs of the DeleteAssessmentFramework operation.
/// </summary>
public sealed record DeleteAssessmentFrameworkRequest
{
    /// <summary>
    /// The identifier for the custom framework.
    /// </summary>
    public required string FrameworkId { get; init; }
}
