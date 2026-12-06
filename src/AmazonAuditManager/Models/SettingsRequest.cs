using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record SettingsRequest
{
    /// <summary>
    /// The Amazon Simple Notification Service (Amazon SNS) topic that Audit Manager sends notifications to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snsTopic")]
    public string? SnsTopic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultAssessmentReportsDestination")]
    public AssessmentReportsDestination? DefaultAssessmentReportsDestination { get; init; }

    /// <summary>
    /// A list of the default audit owners.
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

    /// <summary>
    /// Specifies whether the evidence finder feature is enabled. Change this attribute to enable or disable evidence finder. When you use this attribute to disable evidence finder, Audit Manager deletes the event data store that’s used to query your evidence data. As a result, you can’t re-enable evidence finder and use the feature again. Your only alternative is to deregister and then re-register Audit Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceFinderEnabled")]
    public bool? EvidenceFinderEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deregistrationPolicy")]
    public DeregistrationPolicy? DeregistrationPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultExportDestination")]
    public DefaultExportDestination? DefaultExportDestination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SettingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnsTopic.ValueEquals(other.SnsTopic)
            && DefaultAssessmentReportsDestination.ValueEquals(other.DefaultAssessmentReportsDestination)
            && DefaultProcessOwners.ValueEquals(other.DefaultProcessOwners)
            && KmsKey.ValueEquals(other.KmsKey)
            && EvidenceFinderEnabled.ValueEquals(other.EvidenceFinderEnabled)
            && DeregistrationPolicy.ValueEquals(other.DeregistrationPolicy)
            && DefaultExportDestination.ValueEquals(other.DefaultExportDestination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnsTopic);
        hash.AddValue(DefaultAssessmentReportsDestination);
        hash.AddValue(DefaultProcessOwners);
        hash.AddValue(KmsKey);
        hash.AddValue(EvidenceFinderEnabled);
        hash.AddValue(DeregistrationPolicy);
        hash.AddValue(DefaultExportDestination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
