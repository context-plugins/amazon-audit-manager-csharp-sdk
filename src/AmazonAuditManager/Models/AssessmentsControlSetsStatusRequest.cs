using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record AssessmentsControlSetsStatusRequest
{
    /// <summary>
    /// The status of the control set that's being updated.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAssessmentsControlSetsStatusRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The comment that's related to the status update.
    /// </summary>
    [JsonPropertyName("comment")]
    public required string Comment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
