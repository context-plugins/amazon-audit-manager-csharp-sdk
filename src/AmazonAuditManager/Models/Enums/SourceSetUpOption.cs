using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The setup option for the data source. This option reflects if the evidence collection method is automated or manual. If you don’t provide a value for sourceSetUpOption, Audit Manager automatically infers and populates the correct value based on the sourceType that you specify.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceSetUpOption>))]
public sealed class SourceSetUpOption : OpenStringEnum<SourceSetUpOption>
{
    private SourceSetUpOption(string value) : base(value)
    {
    }

    public static readonly SourceSetUpOption SystemControlsMapping = new("System_Controls_Mapping");

    public static readonly SourceSetUpOption ProceduralControlsMapping = new("Procedural_Controls_Mapping");

    public TResult Match<TResult>(Func<TResult> onSystemControlsMapping,
        Func<TResult> onProceduralControlsMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SystemControlsMapping => onSystemControlsMapping(),
            _ when this == ProceduralControlsMapping => onProceduralControlsMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystemControlsMapping, Action onProceduralControlsMapping, Action<string> otherwise)
    {
        if (this == SystemControlsMapping) onSystemControlsMapping();
        else if (this == ProceduralControlsMapping) onProceduralControlsMapping();
        else otherwise(Value);
    }
}
