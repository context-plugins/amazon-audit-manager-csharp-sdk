using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentsDelegationsRequest
{
    /// <summary>
    /// The API request to batch create delegations in Audit Manager.
    /// </summary>
    [JsonPropertyName("createDelegationRequests")]
    public required IReadOnlyList<CreateDelegationRequest> CreateDelegationRequests
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentsDelegationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreateDelegationRequests.ValueEquals(other.CreateDelegationRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreateDelegationRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
