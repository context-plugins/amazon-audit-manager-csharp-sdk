using System.Threading;
using System.Threading.Tasks;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
