using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The response of the control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResponseEnum>))]
public sealed class ResponseEnum : OpenStringEnum<ResponseEnum>
{
    private ResponseEnum(string value) : base(value)
    {
    }

    public static readonly ResponseEnum Manual = new("MANUAL");

    public static readonly ResponseEnum Automate = new("AUTOMATE");

    public static readonly ResponseEnum Defer = new("DEFER");

    public static readonly ResponseEnum Ignore = new("IGNORE");

    public TResult Match<TResult>(Func<TResult> onManual,
        Func<TResult> onAutomate,
        Func<TResult> onDefer,
        Func<TResult> onIgnore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ when this == Automate => onAutomate(),
            _ when this == Defer => onDefer(),
            _ when this == Ignore => onIgnore(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action onAutomate, Action onDefer, Action onIgnore, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else if (this == Automate) onAutomate();
        else if (this == Defer) onDefer();
        else if (this == Ignore) onIgnore();
        else otherwise(Value);
    }
}
