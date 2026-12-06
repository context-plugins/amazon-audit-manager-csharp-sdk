using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The state of the control. The END_OF_SUPPORT state is applicable to standard controls only. This state indicates that the standard control can still be used to collect evidence, but Audit Manager is no longer updating or maintaining that control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Active = new("ACTIVE");

    public static readonly State EndOfSupport = new("END_OF_SUPPORT");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onEndOfSupport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == EndOfSupport => onEndOfSupport(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onEndOfSupport, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == EndOfSupport) onEndOfSupport();
        else otherwise(Value);
    }
}
