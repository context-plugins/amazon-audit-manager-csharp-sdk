using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record Settings
{
    /// <summary>
    /// Specifies whether Organizations is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAwsOrgEnabled")]
    public bool? IsAwsOrgEnabled { get; init; }

    /// <summary>
    /// The designated Amazon Simple Notification Service (Amazon SNS) topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snsTopic")]
    public string? SnsTopic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultAssessmentReportsDestination")]
    public AssessmentReportsDestination? DefaultAssessmentReportsDestination { get; init; }

    /// <summary>
    /// The designated default audit owners.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultProcessOwners")]
    public IReadOnlyList<Role>? DefaultProcessOwners { get; init; }

    /// <summary>
    /// The KMS key details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKey")]
    public string? KmsKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceFinderEnablement")]
    public EvidenceFinderEnablement? EvidenceFinderEnablement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deregistrationPolicy")]
    public DeregistrationPolicy? DeregistrationPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultExportDestination")]
    public DefaultExportDestination? DefaultExportDestination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Settings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsAwsOrgEnabled.ValueEquals(other.IsAwsOrgEnabled)
            && SnsTopic.ValueEquals(other.SnsTopic)
            && DefaultAssessmentReportsDestination.ValueEquals(other.DefaultAssessmentReportsDestination)
            && DefaultProcessOwners.ValueEquals(other.DefaultProcessOwners)
            && KmsKey.ValueEquals(other.KmsKey)
            && EvidenceFinderEnablement.ValueEquals(other.EvidenceFinderEnablement)
            && DeregistrationPolicy.ValueEquals(other.DeregistrationPolicy)
            && DefaultExportDestination.ValueEquals(other.DefaultExportDestination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsAwsOrgEnabled);
        hash.AddValue(SnsTopic);
        hash.AddValue(DefaultAssessmentReportsDestination);
        hash.AddValue(DefaultProcessOwners);
        hash.AddValue(KmsKey);
        hash.AddValue(EvidenceFinderEnablement);
        hash.AddValue(DeregistrationPolicy);
        hash.AddValue(DefaultExportDestination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
