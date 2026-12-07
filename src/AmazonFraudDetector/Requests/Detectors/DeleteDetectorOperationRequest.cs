using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Detectors;

/// <summary>
/// The inputs of the DeleteDetector operation.
/// </summary>
public sealed record DeleteDetectorOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorDetectorsApi XAmzTarget { get; init; }
}
