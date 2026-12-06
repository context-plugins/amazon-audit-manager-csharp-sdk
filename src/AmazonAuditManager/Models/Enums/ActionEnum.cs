using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies the update action for the share request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Accept = new("ACCEPT");

    public static readonly ActionEnum Decline = new("DECLINE");

    public static readonly ActionEnum Revoke = new("REVOKE");

    public TResult Match<TResult>(Func<TResult> onAccept,
        Func<TResult> onDecline,
        Func<TResult> onRevoke,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accept => onAccept(),
            _ when this == Decline => onDecline(),
            _ when this == Revoke => onRevoke(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccept, Action onDecline, Action onRevoke, Action<string> otherwise)
    {
        if (this == Accept) onAccept();
        else if (this == Decline) onDecline();
        else if (this == Revoke) onRevoke();
        else otherwise(Value);
    }
}
