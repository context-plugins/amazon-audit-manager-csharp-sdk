using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The destination type, such as Amazon S3.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else otherwise(Value);
    }
}
