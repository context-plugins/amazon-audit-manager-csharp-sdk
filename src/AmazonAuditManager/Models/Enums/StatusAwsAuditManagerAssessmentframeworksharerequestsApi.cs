using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The status of the share request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsAuditManagerAssessmentframeworksharerequestsApi>))]
public sealed class StatusAwsAuditManagerAssessmentframeworksharerequestsApi : OpenStringEnum<StatusAwsAuditManagerAssessmentframeworksharerequestsApi>
{
    private StatusAwsAuditManagerAssessmentframeworksharerequestsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Active = new("ACTIVE");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Replicating = new("REPLICATING");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Shared = new("SHARED");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Expiring = new("EXPIRING");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Failed = new("FAILED");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Expired = new("EXPIRED");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Declined = new("DECLINED");

    public static readonly StatusAwsAuditManagerAssessmentframeworksharerequestsApi Revoked = new("REVOKED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onReplicating,
        Func<TResult> onShared,
        Func<TResult> onExpiring,
        Func<TResult> onFailed,
        Func<TResult> onExpired,
        Func<TResult> onDeclined,
        Func<TResult> onRevoked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Replicating => onReplicating(),
            _ when this == Shared => onShared(),
            _ when this == Expiring => onExpiring(),
            _ when this == Failed => onFailed(),
            _ when this == Expired => onExpired(),
            _ when this == Declined => onDeclined(),
            _ when this == Revoked => onRevoked(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onReplicating,
        Action onShared,
        Action onExpiring,
        Action onFailed,
        Action onExpired,
        Action onDeclined,
        Action onRevoked,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Replicating) onReplicating();
        else if (this == Shared) onShared();
        else if (this == Expiring) onExpiring();
        else if (this == Failed) onFailed();
        else if (this == Expired) onExpired();
        else if (this == Declined) onDeclined();
        else if (this == Revoked) onRevoked();
        else otherwise(Value);
    }
}
