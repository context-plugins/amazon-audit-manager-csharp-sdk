using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.SettingsApi;

/// <summary>
/// The inputs of the UpdateSettings operation.
/// </summary>
public sealed record UpdateSettingsRequest
{
    public SettingsRequest? Body { get; init; }
}
