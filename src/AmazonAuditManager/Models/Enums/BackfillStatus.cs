using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the evidence data backfill process. The backfill starts after you enable evidence finder. During this task, Audit Manager populates an event data store with your past two years’ worth of evidence data so that your evidence can be queried. NOT_STARTED means that the backfill hasn’t started yet. IN_PROGRESS means that the backfill is in progress. This can take up to 7 days to complete, depending on the amount of evidence data. COMPLETED means that the backfill is complete. All of your past evidence is now queryable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackfillStatus>))]
public sealed class BackfillStatus : OpenStringEnum<BackfillStatus>
{
    private BackfillStatus(string value) : base(value)
    {
    }

    public static readonly BackfillStatus NotStarted = new("NOT_STARTED");

    public static readonly BackfillStatus InProgress = new("IN_PROGRESS");

    public static readonly BackfillStatus Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted, Action onInProgress, Action onCompleted, Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
