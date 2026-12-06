using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The framework type, such as a standard framework or a custom framework.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsAuditManagerFrameworksApi>))]
public sealed class TypeAwsAuditManagerFrameworksApi : OpenStringEnum<TypeAwsAuditManagerFrameworksApi>
{
    private TypeAwsAuditManagerFrameworksApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsAuditManagerFrameworksApi Standard = new("Standard");

    public static readonly TypeAwsAuditManagerFrameworksApi Custom = new("Custom");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onCustom, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
