using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record Evidence
{
    /// <summary>
    /// The data source where the evidence was collected from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSource")]
    public string? DataSource { get; init; }

    /// <summary>
    /// The identifier for the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceAwsAccountId")]
    public string? EvidenceAwsAccountId { get; init; }

    /// <summary>
    /// The timestamp that represents when the evidence was collected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("time")]
    public DateTimeOffset? Time { get; init; }

    /// <summary>
    /// The Amazon Web Services service that the evidence is collected from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventSource")]
    public string? EventSource { get; init; }

    /// <summary>
    /// The name of the evidence event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventName")]
    public string? EventName { get; init; }

    /// <summary>
    /// The type of automated evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceByType")]
    public string? EvidenceByType { get; init; }

    /// <summary>
    /// The list of resources that are assessed to generate the evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourcesIncluded")]
    public IReadOnlyList<Resource>? ResourcesIncluded { get; init; }

    /// <summary>
    /// The names and values that are used by the evidence event. This includes an attribute name (such as allowUsersToChangePassword) and value (such as true or false).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unique identifier for the user or role that's associated with the evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamId")]
    public string? IamId { get; init; }

    /// <summary>
    /// The evaluation status for automated evidence that falls under the compliance check category. Audit Manager classes evidence as non-compliant if Security Hub CSPM reports a Fail result, or if Config reports a Non-compliant result. Audit Manager classes evidence as compliant if Security Hub CSPM reports a Pass result, or if Config reports a Compliant result. If a compliance check isn't available or applicable, then no compliance evaluation can be made for that evidence. This is the case if the evidence uses Config or Security Hub CSPM as the underlying data source type, but those services aren't
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("complianceCheck")]
    public string? ComplianceCheck { get; init; }

    /// <summary>
    /// The Amazon Web Services account that the evidence is collected from, and its organization path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsOrganization")]
    public string? AwsOrganization { get; init; }

    /// <summary>
    /// The identifier for the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The identifier for the folder that the evidence is stored in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceFolderId")]
    public string? EvidenceFolderId { get; init; }

    /// <summary>
    /// The identifier for the evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Specifies whether the evidence is included in the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentReportSelection")]
    public string? AssessmentReportSelection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Evidence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSource.ValueEquals(other.DataSource)
            && EvidenceAwsAccountId.ValueEquals(other.EvidenceAwsAccountId)
            && Time.ValueEquals(other.Time)
            && EventSource.ValueEquals(other.EventSource)
            && EventName.ValueEquals(other.EventName)
            && EvidenceByType.ValueEquals(other.EvidenceByType)
            && ResourcesIncluded.ValueEquals(other.ResourcesIncluded)
            && Attributes.ValueEquals(other.Attributes)
            && IamId.ValueEquals(other.IamId)
            && ComplianceCheck.ValueEquals(other.ComplianceCheck)
            && AwsOrganization.ValueEquals(other.AwsOrganization)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && EvidenceFolderId.ValueEquals(other.EvidenceFolderId)
            && Id.ValueEquals(other.Id)
            && AssessmentReportSelection.ValueEquals(other.AssessmentReportSelection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSource);
        hash.AddValue(EvidenceAwsAccountId);
        hash.AddValue(Time);
        hash.AddValue(EventSource);
        hash.AddValue(EventName);
        hash.AddValue(EvidenceByType);
        hash.AddValue(ResourcesIncluded);
        hash.AddValue(Attributes);
        hash.AddValue(IamId);
        hash.AddValue(ComplianceCheck);
        hash.AddValue(AwsOrganization);
        hash.AddValue(AwsAccountId);
        hash.AddValue(EvidenceFolderId);
        hash.AddValue(Id);
        hash.AddValue(AssessmentReportSelection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
