using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.DetectorVersion;

/// <summary>
/// The inputs of the DeleteDetectorVersion operation.
/// </summary>
public sealed record DeleteDetectorVersionOperationRequest
{
    public required XAmzTargetDeleteDetectorVersion XAmzTarget { get; init; }
}
