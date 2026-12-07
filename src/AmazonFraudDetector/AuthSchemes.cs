using AmazonFraudDetector.Core;
using AmazonFraudDetector.Core.Authentication;
using AmazonFraudDetector.Core.Authentication.ApiKey;

namespace AmazonFraudDetector;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonFraudDetectorClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_FRAUD_DETECTOR_SIGV4"));
    }
}
