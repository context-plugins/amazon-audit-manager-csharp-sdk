using AmazonAuditManager.Models;

namespace AmazonAuditManager.Requests.Account;

/// <summary>
/// The inputs of the RegisterAccount operation.
/// </summary>
public sealed record RegisterAccountRequest
{
    public AccountRegisterAccountRequest? Body { get; init; }
}
