using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentsRequestUpdateAssessment
{
    /// <summary>
    /// The name of the assessment to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentName")]
    public string? AssessmentName { get; init; }

    /// <summary>
    /// The description of the assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentDescription")]
    public string? AssessmentDescription { get; init; }

    [JsonPropertyName("scope")]
    public required Scope Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentReportsDestination")]
    public AssessmentReportsDestination? AssessmentReportsDestination { get; init; }

    /// <summary>
    /// The list of roles for the assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Role>? Roles { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentsRequestUpdateAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssessmentName.ValueEquals(other.AssessmentName)
            && AssessmentDescription.ValueEquals(other.AssessmentDescription)
            && Scope.ValueEquals(other.Scope)
            && AssessmentReportsDestination.ValueEquals(other.AssessmentReportsDestination)
            && Roles.ValueEquals(other.Roles)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssessmentName);
        hash.AddValue(AssessmentDescription);
        hash.AddValue(Scope);
        hash.AddValue(AssessmentReportsDestination);
        hash.AddValue(Roles);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
