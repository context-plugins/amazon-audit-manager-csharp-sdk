using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AssessmentsBatchDisassociateFromAssessmentReportRequest
{
    /// <summary>
    /// The identifier for the folder that the evidence is stored in.
    /// </summary>
    [JsonPropertyName("evidenceFolderId")]
    public required string EvidenceFolderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of evidence identifiers.
    /// </summary>
    [JsonPropertyName("evidenceIds")]
    public required IReadOnlyList<string> EvidenceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentsBatchDisassociateFromAssessmentReportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvidenceFolderId.ValueEquals(other.EvidenceFolderId)
            && EvidenceIds.ValueEquals(other.EvidenceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvidenceFolderId);
        hash.AddValue(EvidenceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
