using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The status of the control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAssessmentControl>))]
public sealed class StatusAssessmentControl : OpenStringEnum<StatusAssessmentControl>
{
    private StatusAssessmentControl(string value) : base(value)
    {
    }

    public static readonly StatusAssessmentControl UnderReview = new("UNDER_REVIEW");

    public static readonly StatusAssessmentControl Reviewed = new("REVIEWED");

    public static readonly StatusAssessmentControl Inactive = new("INACTIVE");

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
