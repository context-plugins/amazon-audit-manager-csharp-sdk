using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record Insights
{
    /// <summary>
    /// The number of active assessments in Audit Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeAssessmentsCount")]
    public int? ActiveAssessmentsCount { get; init; }

    /// <summary>
    /// The number of compliance check evidence that Audit Manager classified as non-compliant on the lastUpdated date. This includes evidence that was collected from Security Hub CSPM with a Fail ruling, or collected from Config with a Non-compliant ruling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("noncompliantEvidenceCount")]
    public int? NoncompliantEvidenceCount { get; init; }

    /// <summary>
    /// The number of compliance check evidence that Audit Manager classified as compliant on the lastUpdated date. This includes evidence that was collected from Security Hub CSPM with a Pass ruling, or collected from Config with a Compliant ruling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliantEvidenceCount")]
    public int? CompliantEvidenceCount { get; init; }

    /// <summary>
    /// The number of evidence without a compliance check ruling. Evidence is inconclusive when the associated control uses Security Hub CSPM or Config as a data source but you didn't enable those services. This is also the case when a control uses a data source that doesn’t support compliance checks (for example: manual evidence, API calls, or CloudTrail). If evidence has a compliance check status of not applicable, it's classed as inconclusive in Insights data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inconclusiveEvidenceCount")]
    public int? InconclusiveEvidenceCount { get; init; }

    /// <summary>
    /// The number of assessment controls that collected non-compliant evidence on the lastUpdated date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentControlsCountByNoncompliantEvidence")]
    public int? AssessmentControlsCountByNoncompliantEvidence { get; init; }

    /// <summary>
    /// The total number of controls across all active assessments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalAssessmentControlsCount")]
    public int? TotalAssessmentControlsCount { get; init; }

    /// <summary>
    /// The time when the cross-assessment insights were last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
