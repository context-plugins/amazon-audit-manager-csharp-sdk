using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record AssessmentControl
{
    /// <summary>
    /// The identifier for the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The status of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAssessmentControl? Status { get; init; }

    /// <summary>
    /// The response of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("response")]
    public ResponseEnum? Response { get; init; }

    /// <summary>
    /// The list of comments that's attached to the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comments")]
    public IReadOnlyList<ControlComment>? Comments { get; init; }

    /// <summary>
    /// The list of data sources for the evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceSources")]
    public IReadOnlyList<string>? EvidenceSources { get; init; }

    /// <summary>
    /// The amount of evidence that's collected for the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceCount")]
    public int? EvidenceCount { get; init; }

    /// <summary>
    /// The amount of evidence in the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentReportEvidenceCount")]
    public int? AssessmentReportEvidenceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentControl? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && Response.ValueEquals(other.Response)
            && Comments.ValueEquals(other.Comments)
            && EvidenceSources.ValueEquals(other.EvidenceSources)
            && EvidenceCount.ValueEquals(other.EvidenceCount)
            && AssessmentReportEvidenceCount.ValueEquals(other.AssessmentReportEvidenceCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(Response);
        hash.AddValue(Comments);
        hash.AddValue(EvidenceSources);
        hash.AddValue(EvidenceCount);
        hash.AddValue(AssessmentReportEvidenceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
