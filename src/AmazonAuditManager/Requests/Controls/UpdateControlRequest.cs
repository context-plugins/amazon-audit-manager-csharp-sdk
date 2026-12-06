using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Controls;

/// <summary>
/// The inputs of the UpdateControl operation.
/// </summary>
public sealed record UpdateControlRequest
{
    /// <summary>
    /// The identifier for the control.
    /// </summary>
    public required string ControlId { get; init; }

    public ControlsRequestUpdateControl? Body { get; init; }
}
