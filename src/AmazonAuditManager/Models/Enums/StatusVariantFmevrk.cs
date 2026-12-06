using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the assessment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantFmevrk>))]
public sealed class StatusVariantFmevrk : OpenStringEnum<StatusVariantFmevrk>
{
    private StatusVariantFmevrk(string value) : base(value)
    {
    }

    public static readonly StatusVariantFmevrk Active = new("ACTIVE");

    public static readonly StatusVariantFmevrk Inactive = new("INACTIVE");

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
