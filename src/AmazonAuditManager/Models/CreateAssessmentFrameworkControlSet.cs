using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record CreateAssessmentFrameworkControlSet
{
    /// <summary>
    /// The name of the control set.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of controls within the control set. This doesn't contain the control set ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controls")]
    public IReadOnlyList<CreateAssessmentFrameworkControl>? Controls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateAssessmentFrameworkControlSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Controls.ValueEquals(other.Controls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Controls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
