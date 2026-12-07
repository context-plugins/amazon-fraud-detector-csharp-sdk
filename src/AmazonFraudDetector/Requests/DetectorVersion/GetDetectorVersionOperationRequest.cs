using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.DetectorVersion;

/// <summary>
/// The inputs of the GetDetectorVersion operation.
/// </summary>
public sealed record GetDetectorVersionOperationRequest
{
    public required XAmzTargetGetDetectorVersion XAmzTarget { get; init; }
}
