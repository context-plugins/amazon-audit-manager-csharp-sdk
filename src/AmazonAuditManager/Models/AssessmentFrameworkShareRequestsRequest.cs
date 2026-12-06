using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record AssessmentFrameworkShareRequestsRequest
{
    /// <summary>
    /// Specifies whether the share request is a sent request or a received request.
    /// </summary>
    [JsonPropertyName("requestType")]
    public required RequestTypeAssessmentFrameworkShareRequestsRequest RequestType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the update action for the share request.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionEnum Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
