using System.Net.Http;
using AmazonCloudtrail.Api;
using AmazonCloudtrail.Core;
using AmazonCloudtrail.Core.Configuration;
using AmazonCloudtrail.Core.Logging;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail;

/// <summary>
/// Generated from AWS's published Smithy model for AWS CloudTrail. 5 operation(s).
/// </summary>
public sealed class AmazonCloudtrailClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloudtrailClient(HttpClient httpClient, AmazonCloudtrailClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloudtrailClient/2013-11-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2013-11-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUDTRAIL_LOG"),
            "AmazonCloudtrailClient",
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

    public ChannelApi ChannelApi => field ??= new ChannelApi(_rawClient, _server, _auth);

    public Dashboard Dashboard => field ??= new Dashboard(_rawClient, _server, _auth);

    public EventDataStores EventDataStores => field ??= new EventDataStores(_rawClient, _server, _auth);

    public Events Events => field ??= new Events(_rawClient, _server, _auth);

    public Import Import => field ??= new Import(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public QueryApi QueryApi => field ??= new QueryApi(_rawClient, _server, _auth);

    public ResourcePolicy ResourcePolicy => field ??= new ResourcePolicy(_rawClient, _server, _auth);

    public TagApi TagApi => field ??= new TagApi(_rawClient, _server, _auth);

    public Trails Trails => field ??= new Trails(_rawClient, _server, _auth);
}
