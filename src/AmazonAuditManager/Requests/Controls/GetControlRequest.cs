namespace AmazonAuditManager.Requests.Controls;

/// <summary>
/// The inputs of the GetControl operation.
/// </summary>
public sealed record GetControlRequest
{
    /// <summary>
    /// The identifier for the control.
    /// </summary>
    public required string ControlId { get; init; }
}
