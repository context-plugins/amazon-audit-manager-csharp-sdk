using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The status of the control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ControlStatus>))]
public sealed class ControlStatus : OpenStringEnum<ControlStatus>
{
    private ControlStatus(string value) : base(value)
    {
    }

    public static readonly ControlStatus UnderReview = new("UNDER_REVIEW");

    public static readonly ControlStatus Reviewed = new("REVIEWED");

    public static readonly ControlStatus Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onUnderReview,
        Func<TResult> onReviewed,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnderReview => onUnderReview(),
            _ when this == Reviewed => onReviewed(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnderReview, Action onReviewed, Action onInactive, Action<string> otherwise)
    {
        if (this == UnderReview) onUnderReview();
        else if (this == Reviewed) onReviewed();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
