using System.Net.Http;

namespace AmazonAuditManager.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
