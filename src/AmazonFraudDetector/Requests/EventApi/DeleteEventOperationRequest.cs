using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventApi;

/// <summary>
/// The inputs of the DeleteEvent operation.
/// </summary>
public sealed record DeleteEventOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorEventApi XAmzTarget { get; init; }
}
