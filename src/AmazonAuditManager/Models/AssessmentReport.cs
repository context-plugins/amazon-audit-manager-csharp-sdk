using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record AssessmentReport
{
    /// <summary>
    /// The unique identifier for the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name that's given to the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the specified assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The identifier for the specified Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The identifier for the specified assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentId")]
    public string? AssessmentId { get; init; }

    /// <summary>
    /// The name of the associated assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentName")]
    public string? AssessmentName { get; init; }

    /// <summary>
    /// The name of the user who created the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public string? Author { get; init; }

    /// <summary>
    /// The current status of the specified assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsAuditManagerReportsApi? Status { get; init; }

    /// <summary>
    /// Specifies when the assessment report was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
