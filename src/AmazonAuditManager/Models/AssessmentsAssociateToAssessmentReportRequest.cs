using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentsAssociateToAssessmentReportRequest
{
    /// <summary>
    /// The identifier for the folder that the evidence is stored in.
    /// </summary>
    [JsonPropertyName("evidenceFolderId")]
    public required string EvidenceFolderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
