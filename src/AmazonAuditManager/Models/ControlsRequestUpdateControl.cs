using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record ControlsRequestUpdateControl
{
    /// <summary>
    /// The name of the updated control.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional description of the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The steps that you should follow to determine if the control is met.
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
    public required IReadOnlyList<ControlMappingSource> ControlMappingSources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ControlsRequestUpdateControl? other)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
