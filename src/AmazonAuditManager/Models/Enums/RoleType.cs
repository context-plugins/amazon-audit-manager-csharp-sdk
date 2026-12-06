using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The type of customer persona. In CreateAssessment, roleType can only be PROCESS_OWNER. In UpdateSettings, roleType can only be PROCESS_OWNER. In BatchCreateDelegationByAssessment, roleType can only be RESOURCE_OWNER.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleType>))]
public sealed class RoleType : OpenStringEnum<RoleType>
{
    private RoleType(string value) : base(value)
    {
    }

    public static readonly RoleType ProcessOwner = new("PROCESS_OWNER");

    public static readonly RoleType ResourceOwner = new("RESOURCE_OWNER");

    public TResult Match<TResult>(Func<TResult> onProcessOwner,
        Func<TResult> onResourceOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProcessOwner => onProcessOwner(),
            _ when this == ResourceOwner => onResourceOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessOwner, Action onResourceOwner, Action<string> otherwise)
    {
        if (this == ProcessOwner) onProcessOwner();
        else if (this == ResourceOwner) onResourceOwner();
        else otherwise(Value);
    }
}
