using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record AccountRegisterOrganizationAdminAccountRequest
{
    /// <summary>
    /// The identifier for the delegated administrator account.
    /// </summary>
    [JsonPropertyName("adminAccountId")]
    public required string AdminAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
