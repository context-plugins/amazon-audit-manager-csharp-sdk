using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The object that was changed, such as an assessment, control, or control set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectType>))]
public sealed class ObjectType : OpenStringEnum<ObjectType>
{
    private ObjectType(string value) : base(value)
    {
    }

    public static readonly ObjectType Assessment = new("ASSESSMENT");

    public static readonly ObjectType ControlSet = new("CONTROL_SET");

    public static readonly ObjectType Control = new("CONTROL");

    public static readonly ObjectType Delegation = new("DELEGATION");

    public static readonly ObjectType AssessmentReport = new("ASSESSMENT_REPORT");

    public TResult Match<TResult>(Func<TResult> onAssessment,
        Func<TResult> onControlSet,
        Func<TResult> onControl,
        Func<TResult> onDelegation,
        Func<TResult> onAssessmentReport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assessment => onAssessment(),
            _ when this == ControlSet => onControlSet(),
            _ when this == Control => onControl(),
            _ when this == Delegation => onDelegation(),
            _ when this == AssessmentReport => onAssessmentReport(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssessment,
        Action onControlSet,
        Action onControl,
        Action onDelegation,
        Action onAssessmentReport,
        Action<string> otherwise)
    {
        if (this == Assessment) onAssessment();
        else if (this == ControlSet) onControlSet();
        else if (this == Control) onControl();
        else if (this == Delegation) onDelegation();
        else if (this == AssessmentReport) onAssessmentReport();
        else otherwise(Value);
    }
}
