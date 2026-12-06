using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record Url
{
    /// <summary>
    /// The name or word that's used as a hyperlink to the URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hyperlinkName")]
    public string? HyperlinkName { get; init; }

    /// <summary>
    /// The unique identifier for the internet resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
