using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentEvidenceFolder
{
    /// <summary>
    /// The name of the evidence folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The date when the first evidence was added to the evidence folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// The identifier for the assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentId")]
    public string? AssessmentId { get; init; }

    /// <summary>
    /// The identifier for the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlSetId")]
    public string? ControlSetId { get; init; }

    /// <summary>
    /// The unique identifier for the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlId")]
    public string? ControlId { get; init; }

    /// <summary>
    /// The identifier for the folder that the evidence is stored in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Web Services service that the evidence was collected from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSource")]
    public string? DataSource { get; init; }

    /// <summary>
    /// The name of the user who created the evidence folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public string? Author { get; init; }

    /// <summary>
    /// The total amount of evidence in the evidence folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalEvidence")]
    public int? TotalEvidence { get; init; }

    /// <summary>
    /// The total count of evidence that's included in the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentReportSelectionCount")]
    public int? AssessmentReportSelectionCount { get; init; }

    /// <summary>
    /// The name of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlName")]
    public string? ControlName { get; init; }

    /// <summary>
    /// The amount of evidence that's included in the evidence folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceResourcesIncludedCount")]
    public int? EvidenceResourcesIncludedCount { get; init; }

    /// <summary>
    /// The number of evidence that falls under the configuration data category. This evidence is collected from configuration snapshots of other Amazon Web Services services such as Amazon EC2, Amazon S3, or IAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceByTypeConfigurationDataCount")]
    public int? EvidenceByTypeConfigurationDataCount { get; init; }

    /// <summary>
    /// The number of evidence that falls under the manual category. This evidence is imported manually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceByTypeManualCount")]
    public int? EvidenceByTypeManualCount { get; init; }

    /// <summary>
    /// The number of evidence that falls under the compliance check category. This evidence is collected from Config or Security Hub CSPM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceByTypeComplianceCheckCount")]
    public int? EvidenceByTypeComplianceCheckCount { get; init; }

    /// <summary>
    /// The total number of issues that were reported directly from Security Hub CSPM, Config, or both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceByTypeComplianceCheckIssuesCount")]
    public int? EvidenceByTypeComplianceCheckIssuesCount { get; init; }

    /// <summary>
    /// The number of evidence that falls under the user activity category. This evidence is collected from CloudTrail logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceByTypeUserActivityCount")]
    public int? EvidenceByTypeUserActivityCount { get; init; }

    /// <summary>
    /// The total number of Amazon Web Services resources that were assessed to generate the evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceAwsServiceSourceCount")]
    public int? EvidenceAwsServiceSourceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
