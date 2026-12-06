using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentReportsIntegrityRequest
{
    /// <summary>
    /// The relative path of the Amazon S3 bucket that the assessment report is stored in.
    /// </summary>
    [JsonPropertyName("s3RelativePath")]
    public required string S3RelativePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
