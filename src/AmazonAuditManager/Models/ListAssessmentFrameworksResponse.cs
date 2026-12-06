using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record ListAssessmentFrameworksResponse
{
    /// <summary>
    /// A list of metadata that the ListAssessmentFrameworks API returns for each framework.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frameworkMetadataList")]
    public IReadOnlyList<AssessmentFrameworkMetadata>? FrameworkMetadataList { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAssessmentFrameworksResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FrameworkMetadataList.ValueEquals(other.FrameworkMetadataList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FrameworkMetadataList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
