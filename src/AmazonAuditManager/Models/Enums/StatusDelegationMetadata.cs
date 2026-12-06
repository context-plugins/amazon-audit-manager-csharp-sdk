using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the delegation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDelegationMetadata>))]
public sealed class StatusDelegationMetadata : OpenStringEnum<StatusDelegationMetadata>
{
    private StatusDelegationMetadata(string value) : base(value)
    {
    }

    public static readonly StatusDelegationMetadata InProgress = new("IN_PROGRESS");

    public static readonly StatusDelegationMetadata UnderReview = new("UNDER_REVIEW");

    public static readonly StatusDelegationMetadata Complete = new("COMPLETE");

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
