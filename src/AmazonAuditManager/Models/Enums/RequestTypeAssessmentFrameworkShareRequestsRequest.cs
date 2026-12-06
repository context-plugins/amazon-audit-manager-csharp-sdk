using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies whether the share request is a sent request or a received request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequestTypeAssessmentFrameworkShareRequestsRequest>))]
public sealed class RequestTypeAssessmentFrameworkShareRequestsRequest : OpenStringEnum<RequestTypeAssessmentFrameworkShareRequestsRequest>
{
    private RequestTypeAssessmentFrameworkShareRequestsRequest(string value) : base(value)
    {
    }

    public static readonly RequestTypeAssessmentFrameworkShareRequestsRequest Sent = new("SENT");

    public static readonly RequestTypeAssessmentFrameworkShareRequestsRequest Received = new("RECEIVED");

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
