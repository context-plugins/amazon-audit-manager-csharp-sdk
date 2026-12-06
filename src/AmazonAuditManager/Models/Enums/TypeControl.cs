using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies whether the control is a standard control or a custom control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeControl>))]
public sealed class TypeControl : OpenStringEnum<TypeControl>
{
    private TypeControl(string value) : base(value)
    {
    }

    public static readonly TypeControl Standard = new("Standard");

    public static readonly TypeControl Custom = new("Custom");

    public static readonly TypeControl Core = new("Core");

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
