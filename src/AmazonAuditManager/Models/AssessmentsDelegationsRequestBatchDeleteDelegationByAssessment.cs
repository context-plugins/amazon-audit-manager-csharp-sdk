using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentsDelegationsRequestBatchDeleteDelegationByAssessment
{
    /// <summary>
    /// The identifiers for the delegations.
    /// </summary>
    [JsonPropertyName("delegationIds")]
    public required IReadOnlyList<string> DelegationIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentsDelegationsRequestBatchDeleteDelegationByAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DelegationIds.ValueEquals(other.DelegationIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DelegationIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
