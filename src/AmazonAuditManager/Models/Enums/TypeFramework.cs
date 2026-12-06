using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies whether the framework is a standard framework or a custom framework.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFramework>))]
public sealed class TypeFramework : OpenStringEnum<TypeFramework>
{
    private TypeFramework(string value) : base(value)
    {
    }

    public static readonly TypeFramework Standard = new("Standard");

    public static readonly TypeFramework Custom = new("Custom");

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
