using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ControlType>))]
public sealed class ControlType : OpenStringEnum<ControlType>
{
    private ControlType(string value) : base(value)
    {
    }

    public static readonly ControlType Standard = new("Standard");

    public static readonly ControlType Custom = new("Custom");

    public static readonly ControlType Core = new("Core");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onCustom,
        Func<TResult> onCore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Custom => onCustom(),
            _ when this == Core => onCore(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onCustom, Action onCore, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Custom) onCustom();
        else if (this == Core) onCore();
        else otherwise(Value);
    }
}
