using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Account;

/// <summary>
/// The inputs of the RegisterOrganizationAdminAccount operation.
/// </summary>
public sealed record RegisterOrganizationAdminAccountRequest
{
    public AccountRegisterOrganizationAdminAccountRequest? Body { get; init; }
}
