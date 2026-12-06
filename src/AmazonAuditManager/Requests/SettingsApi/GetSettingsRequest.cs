using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Requests.SettingsApi;

/// <summary>
/// The inputs of the GetSettings operation.
/// </summary>
public sealed record GetSettingsRequest
{
    /// <summary>
    /// The list of setting attribute enum values.
    /// </summary>
    public required AttributeEnum Attribute { get; init; }
}
