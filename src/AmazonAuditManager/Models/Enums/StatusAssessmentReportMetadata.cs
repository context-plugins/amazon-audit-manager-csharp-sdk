using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the assessment report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAssessmentReportMetadata>))]
public sealed class StatusAssessmentReportMetadata : OpenStringEnum<StatusAssessmentReportMetadata>
{
    private StatusAssessmentReportMetadata(string value) : base(value)
    {
    }

    public static readonly StatusAssessmentReportMetadata Complete = new("COMPLETE");

    public static readonly StatusAssessmentReportMetadata InProgress = new("IN_PROGRESS");

    public static readonly StatusAssessmentReportMetadata Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
