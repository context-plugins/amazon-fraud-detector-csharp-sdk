using System.Net.Http;
using AmazonFraudDetector.Api;
using AmazonFraudDetector.Core;
using AmazonFraudDetector.Core.Configuration;
using AmazonFraudDetector.Core.Logging;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Fraud Detector. 4 operation(s).
/// </summary>
public sealed class AmazonFraudDetectorClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonFraudDetectorClient(HttpClient httpClient, AmazonFraudDetectorClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonFraudDetectorClient/2019-11-15 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-11-15"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_FRAUD_DETECTOR_LOG"),
            "AmazonFraudDetectorClient",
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

    public BatchImportJob BatchImportJob => field ??= new BatchImportJob(_rawClient, _server, _auth);

    public BatchPredictionJob BatchPredictionJob => field ??= new BatchPredictionJob(_rawClient, _server, _auth);

    public DetectorVersion DetectorVersion => field ??= new DetectorVersion(_rawClient, _server, _auth);

    public Detectors Detectors => field ??= new Detectors(_rawClient, _server, _auth);

    public EntityTypeApi EntityTypeApi => field ??= new EntityTypeApi(_rawClient, _server, _auth);

    public EventApi EventApi => field ??= new EventApi(_rawClient, _server, _auth);

    public EventTypes EventTypes => field ??= new EventTypes(_rawClient, _server, _auth);

    public ExternalModelApi ExternalModelApi => field ??= new ExternalModelApi(_rawClient, _server, _auth);

    public Labels Labels => field ??= new Labels(_rawClient, _server, _auth);

    public ListApi ListApi => field ??= new ListApi(_rawClient, _server, _auth);

    public ModelVersionApi ModelVersionApi => field ??= new ModelVersionApi(_rawClient, _server, _auth);

    public ModelsApi ModelsApi => field ??= new ModelsApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public OutcomeApi OutcomeApi => field ??= new OutcomeApi(_rawClient, _server, _auth);

    public Predictions Predictions => field ??= new Predictions(_rawClient, _server, _auth);

    public Rules Rules => field ??= new Rules(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public VariableApi VariableApi => field ??= new VariableApi(_rawClient, _server, _auth);
}
