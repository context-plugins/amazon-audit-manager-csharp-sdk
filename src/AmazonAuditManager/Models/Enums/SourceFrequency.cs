using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies how often evidence is collected from the control mapping source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceFrequency>))]
public sealed class SourceFrequency : OpenStringEnum<SourceFrequency>
{
    private SourceFrequency(string value) : base(value)
    {
    }

    public static readonly SourceFrequency Daily = new("DAILY");

    public static readonly SourceFrequency Weekly = new("WEEKLY");

    public static readonly SourceFrequency Monthly = new("MONTHLY");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onWeekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
