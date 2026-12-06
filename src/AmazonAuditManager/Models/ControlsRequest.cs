using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record ControlsRequest
{
    /// <summary>
    /// The name of the control.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The steps to follow to determine if the control is satisfied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testingInformation")]
    public string? TestingInformation { get; init; }

    /// <summary>
    /// The title of the action plan for remediating the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionPlanTitle")]
    public string? ActionPlanTitle { get; init; }

    /// <summary>
    /// The recommended actions to carry out if the control isn't fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionPlanInstructions")]
    public string? ActionPlanInstructions { get; init; }

    /// <summary>
    /// The data mapping sources for the control.
    /// </summary>
    [JsonPropertyName("controlMappingSources")]
    public required IReadOnlyList<CreateControlMappingSource> ControlMappingSources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags that are associated with the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ControlsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && TestingInformation.ValueEquals(other.TestingInformation)
            && ActionPlanTitle.ValueEquals(other.ActionPlanTitle)
            && ActionPlanInstructions.ValueEquals(other.ActionPlanInstructions)
            && ControlMappingSources.ValueEquals(other.ControlMappingSources)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(TestingInformation);
        hash.AddValue(ActionPlanTitle);
        hash.AddValue(ActionPlanInstructions);
        hash.AddValue(ControlMappingSources);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
