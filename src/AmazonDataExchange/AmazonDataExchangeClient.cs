using System.Net.Http;
using AmazonDataExchange.Api;
using AmazonDataExchange.Core;
using AmazonDataExchange.Core.Configuration;
using AmazonDataExchange.Core.Logging;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Data Exchange. 4 operation(s).
/// </summary>
public sealed class AmazonDataExchangeClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDataExchangeClient(HttpClient httpClient, AmazonDataExchangeClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDataExchangeClient/2017-07-25 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-07-25"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DATA_EXCHANGE_LOG"),
            "AmazonDataExchangeClient",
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

    public Assets Assets => field ??= new Assets(_rawClient, _server, _auth);

    public DataGrants DataGrants => field ??= new DataGrants(_rawClient, _server, _auth);

    public Datasets Datasets => field ??= new Datasets(_rawClient, _server, _auth);

    public EventActions EventActions => field ??= new EventActions(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Revisions Revisions => field ??= new Revisions(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
