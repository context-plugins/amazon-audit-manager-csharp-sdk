using System.Net.Http;
using AmazonAuditManager.Api;
using AmazonAuditManager.Core;
using AmazonAuditManager.Core.Configuration;
using AmazonAuditManager.Core.Logging;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Audit Manager. 6 operation(s).
/// </summary>
public sealed class AmazonAuditManagerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonAuditManagerClient(HttpClient httpClient, AmazonAuditManagerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonAuditManagerClient/2017-07-25 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-07-25"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_AUDIT_MANAGER_LOG"),
            "AmazonAuditManagerClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Account Account => field ??= new Account(_rawClient, _server, _auth);

    public Assessmentframeworksharerequests Assessmentframeworksharerequests =>
        field ??= new Assessmentframeworksharerequests(_rawClient, _server, _auth);

    public Assessments Assessments => field ??= new Assessments(_rawClient, _server, _auth);

    public Controls Controls => field ??= new Controls(_rawClient, _server, _auth);

    public Delegations Delegations => field ??= new Delegations(_rawClient, _server, _auth);

    public EvidenceApi EvidenceApi => field ??= new EvidenceApi(_rawClient, _server, _auth);

    public Frameworks Frameworks => field ??= new Frameworks(_rawClient, _server, _auth);

    public InsightsApi InsightsApi => field ??= new InsightsApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Reports Reports => field ??= new Reports(_rawClient, _server, _auth);

    public SettingsApi SettingsApi => field ??= new SettingsApi(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
