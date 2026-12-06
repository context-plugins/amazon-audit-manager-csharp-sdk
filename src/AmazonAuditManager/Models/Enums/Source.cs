using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source AwsCloudtrail = new("AWS_Cloudtrail");

    public static readonly Source AwsConfig = new("AWS_Config");

    public static readonly Source AwsSecurityHub = new("AWS_Security_Hub");

    public static readonly Source AwsApiCall = new("AWS_API_Call");

    public static readonly Source Manual = new("MANUAL");

    public TResult Match<TResult>(Func<TResult> onAwsCloudtrail,
        Func<TResult> onAwsConfig,
        Func<TResult> onAwsSecurityHub,
        Func<TResult> onAwsApiCall,
        Func<TResult> onManual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCloudtrail => onAwsCloudtrail(),
            _ when this == AwsConfig => onAwsConfig(),
            _ when this == AwsSecurityHub => onAwsSecurityHub(),
            _ when this == AwsApiCall => onAwsApiCall(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloudtrail,
        Action onAwsConfig,
        Action onAwsSecurityHub,
        Action onAwsApiCall,
        Action onManual,
        Action<string> otherwise)
    {
        if (this == AwsCloudtrail) onAwsCloudtrail();
        else if (this == AwsConfig) onAwsConfig();
        else if (this == AwsSecurityHub) onAwsSecurityHub();
        else if (this == AwsApiCall) onAwsApiCall();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
