using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The status of the delegation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDelegation>))]
public sealed class StatusDelegation : OpenStringEnum<StatusDelegation>
{
    private StatusDelegation(string value) : base(value)
    {
    }

    public static readonly StatusDelegation InProgress = new("IN_PROGRESS");

    public static readonly StatusDelegation UnderReview = new("UNDER_REVIEW");

    public static readonly StatusDelegation Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onUnderReview,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == UnderReview => onUnderReview(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onUnderReview, Action onComplete, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == UnderReview) onUnderReview();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
