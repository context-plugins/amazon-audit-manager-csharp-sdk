using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Controls;

/// <summary>
/// The inputs of the CreateControl operation.
/// </summary>
public sealed record CreateControlRequest
{
    public ControlsRequest? Body { get; init; }
}
