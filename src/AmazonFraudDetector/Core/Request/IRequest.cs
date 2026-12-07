using System.Net.Http;

namespace AmazonFraudDetector.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
