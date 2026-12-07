using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.DetectorVersion;

/// <summary>
/// The inputs of the UpdateDetectorVersion operation.
/// </summary>
public sealed record UpdateDetectorVersionOperationRequest
{
    public required XAmzTargetUpdateDetectorVersion XAmzTarget { get; init; }
}
