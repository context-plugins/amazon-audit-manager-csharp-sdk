namespace AmazonAuditManager.Requests.Controls;

/// <summary>
/// The inputs of the DeleteControl operation.
/// </summary>
public sealed record DeleteControlRequest
{
    /// <summary>
    /// The unique identifier for the control.
    /// </summary>
    public required string ControlId { get; init; }
}
