using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The current status of the evidence finder feature and the related event data store. ENABLE_IN_PROGRESS means that you requested to enable evidence finder. An event data store is currently being created to support evidence finder queries. ENABLED means that an event data store was successfully created and evidence finder is enabled. We recommend that you wait 7 days until the event data store is backfilled with your past two years’ worth of evidence data. You can use evidence finder in the meantime, but not all data might be available until the backfill is complete. DISABLE_IN_PROGRESS means th
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnablementStatus>))]
public sealed class EnablementStatus : OpenStringEnum<EnablementStatus>
{
    private EnablementStatus(string value) : base(value)
    {
    }

    public static readonly EnablementStatus Enabled = new("ENABLED");

    public static readonly EnablementStatus Disabled = new("DISABLED");

    public static readonly EnablementStatus EnableInProgress = new("ENABLE_IN_PROGRESS");

    public static readonly EnablementStatus DisableInProgress = new("DISABLE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnableInProgress,
        Func<TResult> onDisableInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == EnableInProgress => onEnableInProgress(),
            _ when this == DisableInProgress => onDisableInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onEnableInProgress,
        Action onDisableInProgress,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == EnableInProgress) onEnableInProgress();
        else if (this == DisableInProgress) onDisableInProgress();
        else otherwise(Value);
    }
}
