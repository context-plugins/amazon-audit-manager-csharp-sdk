using AmazonAuditManager.Core;
using AmazonAuditManager.Core.Authentication;
using AmazonAuditManager.Core.Authentication.ApiKey;

namespace AmazonAuditManager;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAuditManagerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_AUDIT_MANAGER_SIGV4"));
    }
}
