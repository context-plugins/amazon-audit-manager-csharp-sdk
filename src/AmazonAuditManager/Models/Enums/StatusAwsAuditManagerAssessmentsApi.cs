using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The overall status of the assessment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsAuditManagerAssessmentsApi>))]
public sealed class StatusAwsAuditManagerAssessmentsApi : OpenStringEnum<StatusAwsAuditManagerAssessmentsApi>
{
    private StatusAwsAuditManagerAssessmentsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsAuditManagerAssessmentsApi Active = new("ACTIVE");

    public static readonly StatusAwsAuditManagerAssessmentsApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
