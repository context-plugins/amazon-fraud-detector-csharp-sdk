using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Detectors;

/// <summary>
/// The inputs of the PutDetector operation.
/// </summary>
public sealed record PutDetectorOperationRequest
{
    public required XAmzTargetPutDetector XAmzTarget { get; init; }
}
