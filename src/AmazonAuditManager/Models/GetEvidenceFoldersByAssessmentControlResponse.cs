using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record GetEvidenceFoldersByAssessmentControlResponse
{
    /// <summary>
    /// The list of evidence folders that the GetEvidenceFoldersByAssessmentControl API returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidenceFolders")]
    public IReadOnlyList<AssessmentEvidenceFolder>? EvidenceFolders { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEvidenceFoldersByAssessmentControlResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvidenceFolders.ValueEquals(other.EvidenceFolders)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvidenceFolders);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
