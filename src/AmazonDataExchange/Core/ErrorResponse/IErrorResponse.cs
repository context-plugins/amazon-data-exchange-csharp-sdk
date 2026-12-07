using System.Threading;
using System.Threading.Tasks;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
