using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record AssessmentsControlSetsControlsControlIdRequest
{
    /// <summary>
    /// The status of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlStatus")]
    public ControlStatus? ControlStatus { get; init; }

    /// <summary>
    /// The comment body text for the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commentBody")]
    public string? CommentBody { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
