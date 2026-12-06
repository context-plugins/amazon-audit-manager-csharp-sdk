using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FrameworkType>))]
public sealed class FrameworkType : OpenStringEnum<FrameworkType>
{
    private FrameworkType(string value) : base(value)
    {
    }

    public static readonly FrameworkType Standard = new("Standard");

    public static readonly FrameworkType Custom = new("Custom");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onCustom, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
