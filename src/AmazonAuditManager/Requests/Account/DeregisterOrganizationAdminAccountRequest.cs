using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Account;

/// <summary>
/// The inputs of the DeregisterOrganizationAdminAccount operation.
/// </summary>
public sealed record DeregisterOrganizationAdminAccountRequest
{
    public AccountDeregisterOrganizationAdminAccountRequest? Body { get; init; }
}
