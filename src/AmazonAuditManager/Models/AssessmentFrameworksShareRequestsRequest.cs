using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentFrameworksShareRequestsRequest
{
    /// <summary>
    /// The Amazon Web Services account of the recipient.
    /// </summary>
    [JsonPropertyName("destinationAccount")]
    public required string DestinationAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region of the recipient.
    /// </summary>
    [JsonPropertyName("destinationRegion")]
    public required string DestinationRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional comment from the sender about the share request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
