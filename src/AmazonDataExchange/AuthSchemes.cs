using AmazonDataExchange.Core;
using AmazonDataExchange.Core.Authentication;
using AmazonDataExchange.Core.Authentication.ApiKey;

namespace AmazonDataExchange;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDataExchangeClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DATA_EXCHANGE_SIGV4"));
    }
}
