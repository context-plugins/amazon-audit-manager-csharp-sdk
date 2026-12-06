using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the control set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAssessmentControlSet>))]
public sealed class StatusAssessmentControlSet : OpenStringEnum<StatusAssessmentControlSet>
{
    private StatusAssessmentControlSet(string value) : base(value)
    {
    }

    public static readonly StatusAssessmentControlSet Active = new("ACTIVE");

    public static readonly StatusAssessmentControlSet UnderReview = new("UNDER_REVIEW");

    public static readonly StatusAssessmentControlSet Reviewed = new("REVIEWED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onUnderReview,
        Func<TResult> onReviewed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == UnderReview => onUnderReview(),
            _ when this == Reviewed => onReviewed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onUnderReview, Action onReviewed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == UnderReview) onUnderReview();
        else if (this == Reviewed) onReviewed();
        else otherwise(Value);
    }
}
