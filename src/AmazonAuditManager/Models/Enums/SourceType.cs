using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies which type of data source is used to collect evidence. The source can be an individual data source type, such as AWS_Cloudtrail, AWS_Config, AWS_Security_Hub, AWS_API_Call, or MANUAL. The source can also be a managed grouping of data sources, such as a Core_Control or a Common_Control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType AwsCloudtrail = new("AWS_Cloudtrail");

    public static readonly SourceType AwsConfig = new("AWS_Config");

    public static readonly SourceType AwsSecurityHub = new("AWS_Security_Hub");

    public static readonly SourceType AwsApiCall = new("AWS_API_Call");

    public static readonly SourceType Manual = new("MANUAL");

    public static readonly SourceType CommonControl = new("Common_Control");

    public static readonly SourceType CoreControl = new("Core_Control");

    public TResult Match<TResult>(Func<TResult> onAwsCloudtrail,
        Func<TResult> onAwsConfig,
        Func<TResult> onAwsSecurityHub,
        Func<TResult> onAwsApiCall,
        Func<TResult> onManual,
        Func<TResult> onCommonControl,
        Func<TResult> onCoreControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCloudtrail => onAwsCloudtrail(),
            _ when this == AwsConfig => onAwsConfig(),
            _ when this == AwsSecurityHub => onAwsSecurityHub(),
            _ when this == AwsApiCall => onAwsApiCall(),
            _ when this == Manual => onManual(),
            _ when this == CommonControl => onCommonControl(),
            _ when this == CoreControl => onCoreControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloudtrail,
        Action onAwsConfig,
        Action onAwsSecurityHub,
        Action onAwsApiCall,
        Action onManual,
        Action onCommonControl,
        Action onCoreControl,
        Action<string> otherwise)
    {
        if (this == AwsCloudtrail) onAwsCloudtrail();
        else if (this == AwsConfig) onAwsConfig();
        else if (this == AwsSecurityHub) onAwsSecurityHub();
        else if (this == AwsApiCall) onAwsApiCall();
        else if (this == Manual) onManual();
        else if (this == CommonControl) onCommonControl();
        else if (this == CoreControl) onCoreControl();
        else otherwise(Value);
    }
}
