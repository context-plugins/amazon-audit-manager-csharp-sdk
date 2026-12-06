using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record GetAccountStatusResponse
{
    /// <summary>
    /// The status of the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetAccountStatusResponse? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
