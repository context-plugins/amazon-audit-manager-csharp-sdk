using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The status of the Amazon Web Services account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetAccountStatusResponse>))]
public sealed class StatusGetAccountStatusResponse : OpenStringEnum<StatusGetAccountStatusResponse>
{
    private StatusGetAccountStatusResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetAccountStatusResponse Active = new("ACTIVE");

    public static readonly StatusGetAccountStatusResponse Inactive = new("INACTIVE");

    public static readonly StatusGetAccountStatusResponse PendingActivation = new("PENDING_ACTIVATION");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onPendingActivation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == PendingActivation => onPendingActivation(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onPendingActivation, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == PendingActivation) onPendingActivation();
        else otherwise(Value);
    }
}
