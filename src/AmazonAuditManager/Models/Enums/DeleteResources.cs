using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// Specifies which Audit Manager data will be deleted when you deregister Audit Manager. If you set the value to ALL, all of your data is deleted within seven days of deregistration. If you set the value to DEFAULT, none of your data is deleted at the time of deregistration. However, keep in mind that the Audit Manager data retention policy still applies. As a result, any evidence data will be deleted two years after its creation date. Your other Audit Manager resources will continue to exist indefinitely.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeleteResources>))]
public sealed class DeleteResources : OpenStringEnum<DeleteResources>
{
    private DeleteResources(string value) : base(value)
    {
    }

    public static readonly DeleteResources All = new("ALL");

    public static readonly DeleteResources Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onDefault, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
