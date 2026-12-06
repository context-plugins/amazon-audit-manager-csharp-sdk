using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The status of the control set that's being updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAssessmentsControlSetsStatusRequest>))]
public sealed class StatusAssessmentsControlSetsStatusRequest : OpenStringEnum<StatusAssessmentsControlSetsStatusRequest>
{
    private StatusAssessmentsControlSetsStatusRequest(string value) : base(value)
    {
    }

    public static readonly StatusAssessmentsControlSetsStatusRequest Active = new("ACTIVE");

    public static readonly StatusAssessmentsControlSetsStatusRequest UnderReview = new("UNDER_REVIEW");

    public static readonly StatusAssessmentsControlSetsStatusRequest Reviewed = new("REVIEWED");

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
