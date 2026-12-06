using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record CreateControlResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("control")]
    public Control? Control { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
