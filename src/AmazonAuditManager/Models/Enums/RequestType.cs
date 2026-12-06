using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RequestType>))]
public sealed class RequestType : OpenStringEnum<RequestType>
{
    private RequestType(string value) : base(value)
    {
    }

    public static readonly RequestType Sent = new("SENT");

    public static readonly RequestType Received = new("RECEIVED");

    public TResult Match<TResult>(Func<TResult> onSent, Func<TResult> onReceived, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sent => onSent(),
            _ when this == Received => onReceived(),
            _ => otherwise(Value)
        };

    public void Match(Action onSent, Action onReceived, Action<string> otherwise)
    {
        if (this == Sent) onSent();
        else if (this == Received) onReceived();
        else otherwise(Value);
    }
}
