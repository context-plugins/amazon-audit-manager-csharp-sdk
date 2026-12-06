using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Models.Enums;

namespace AmazonAuditManager.Models;

public record AssessmentControlSet
{
    /// <summary>
    /// The identifier of the control set in the assessment. This is the control set name in a plain string format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The description for the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current status of the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAssessmentControlSet? Status { get; init; }

    /// <summary>
    /// The roles that are associated with the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Role>? Roles { get; init; }

    /// <summary>
    /// The list of controls that's contained with the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controls")]
    public IReadOnlyList<AssessmentControl>? Controls { get; init; }

    /// <summary>
    /// The delegations that are associated with the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delegations")]
    public IReadOnlyList<Delegation>? Delegations { get; init; }

    /// <summary>
    /// The total number of evidence objects that are retrieved automatically for the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemEvidenceCount")]
    public int? SystemEvidenceCount { get; init; }

    /// <summary>
    /// The total number of evidence objects that are uploaded manually to the control set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manualEvidenceCount")]
    public int? ManualEvidenceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentControlSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && Roles.ValueEquals(other.Roles)
            && Controls.ValueEquals(other.Controls)
            && Delegations.ValueEquals(other.Delegations)
            && SystemEvidenceCount.ValueEquals(other.SystemEvidenceCount)
            && ManualEvidenceCount.ValueEquals(other.ManualEvidenceCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(Roles);
        hash.AddValue(Controls);
        hash.AddValue(Delegations);
        hash.AddValue(SystemEvidenceCount);
        hash.AddValue(ManualEvidenceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
