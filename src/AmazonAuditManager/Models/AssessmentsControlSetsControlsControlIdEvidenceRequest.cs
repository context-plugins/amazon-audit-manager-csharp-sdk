using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentsControlSetsControlsControlIdEvidenceRequest
{
    /// <summary>
    /// The list of manual evidence objects.
    /// </summary>
    [JsonPropertyName("manualEvidence")]
    public required IReadOnlyList<ManualEvidence> ManualEvidence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentsControlSetsControlsControlIdEvidenceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ManualEvidence.ValueEquals(other.ManualEvidence)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ManualEvidence);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
