using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the specified assessment report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsAuditManagerReportsApi>))]
public sealed class StatusAwsAuditManagerReportsApi : OpenStringEnum<StatusAwsAuditManagerReportsApi>
{
    private StatusAwsAuditManagerReportsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsAuditManagerReportsApi Complete = new("COMPLETE");

    public static readonly StatusAwsAuditManagerReportsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsAuditManagerReportsApi Failed = new("FAILED");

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
