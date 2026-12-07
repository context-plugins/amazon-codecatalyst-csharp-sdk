using System.Net.Http;
using AmazonCodecatalyst.Api;
using AmazonCodecatalyst.Core;
using AmazonCodecatalyst.Core.Configuration;
using AmazonCodecatalyst.Core.Logging;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon CodeCatalyst. 3 operation(s).
/// </summary>
public sealed class AmazonCodecatalystClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCodecatalystClient(HttpClient httpClient, AmazonCodecatalystClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCodecatalystClient/2022-09-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2022-09-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CODECATALYST_LOG"),
            "AmazonCodecatalystClient",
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

    public AccessTokens AccessTokens => field ??= new AccessTokens(_rawClient, _server, _auth);

    public Devenvironments Devenvironments => field ??= new Devenvironments(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Session Session => field ??= new Session(_rawClient, _server, _auth);

    public Spaces Spaces => field ??= new Spaces(_rawClient, _server, _auth);

    public UserDetails UserDetails => field ??= new UserDetails(_rawClient, _server, _auth);

    public Workflowruns Workflowruns => field ??= new Workflowruns(_rawClient, _server, _auth);
}
