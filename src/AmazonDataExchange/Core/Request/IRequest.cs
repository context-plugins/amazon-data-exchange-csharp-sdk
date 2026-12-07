using System.Net.Http;

namespace AmazonDataExchange.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
