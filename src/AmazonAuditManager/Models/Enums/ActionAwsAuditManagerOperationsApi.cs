using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The action that was performed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAwsAuditManagerOperationsApi>))]
public sealed class ActionAwsAuditManagerOperationsApi : OpenStringEnum<ActionAwsAuditManagerOperationsApi>
{
    private ActionAwsAuditManagerOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionAwsAuditManagerOperationsApi Create = new("CREATE");

    public static readonly ActionAwsAuditManagerOperationsApi UpdateMetadata = new("UPDATE_METADATA");

    public static readonly ActionAwsAuditManagerOperationsApi Active = new("ACTIVE");

    public static readonly ActionAwsAuditManagerOperationsApi Inactive = new("INACTIVE");

    public static readonly ActionAwsAuditManagerOperationsApi Delete = new("DELETE");

    public static readonly ActionAwsAuditManagerOperationsApi UnderReview = new("UNDER_REVIEW");

    public static readonly ActionAwsAuditManagerOperationsApi Reviewed = new("REVIEWED");

    public static readonly ActionAwsAuditManagerOperationsApi ImportEvidence = new("IMPORT_EVIDENCE");

    public TResult Match<TResult>(Func<TResult> onCreate,
        Func<TResult> onUpdateMetadata,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onDelete,
        Func<TResult> onUnderReview,
        Func<TResult> onReviewed,
        Func<TResult> onImportEvidence,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Create => onCreate(),
            _ when this == UpdateMetadata => onUpdateMetadata(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Delete => onDelete(),
            _ when this == UnderReview => onUnderReview(),
            _ when this == Reviewed => onReviewed(),
            _ when this == ImportEvidence => onImportEvidence(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreate,
        Action onUpdateMetadata,
        Action onActive,
        Action onInactive,
        Action onDelete,
        Action onUnderReview,
        Action onReviewed,
        Action onImportEvidence,
        Action<string> otherwise)
    {
        if (this == Create) onCreate();
        else if (this == UpdateMetadata) onUpdateMetadata();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Delete) onDelete();
        else if (this == UnderReview) onUnderReview();
        else if (this == Reviewed) onReviewed();
        else if (this == ImportEvidence) onImportEvidence();
        else otherwise(Value);
    }
}
