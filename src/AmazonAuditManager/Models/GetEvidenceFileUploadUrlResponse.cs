using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record GetEvidenceFileUploadUrlResponse
{
    /// <summary>
    /// The name of the uploaded manual evidence file that the presigned URL was generated for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceFileName")]
    public string? EvidenceFileName { get; init; }

    /// <summary>
    /// The presigned URL that was generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uploadUrl")]
    public string? UploadUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
