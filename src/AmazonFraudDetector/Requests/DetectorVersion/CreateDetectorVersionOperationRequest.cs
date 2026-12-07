using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.DetectorVersion;

/// <summary>
/// The inputs of the CreateDetectorVersion operation.
/// </summary>
public sealed record CreateDetectorVersionOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorDetectorVersionApi XAmzTarget { get; init; }
}
