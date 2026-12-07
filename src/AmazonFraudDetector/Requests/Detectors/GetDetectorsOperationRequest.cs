using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Detectors;

/// <summary>
/// The inputs of the GetDetectors operation.
/// </summary>
public sealed record GetDetectorsOperationRequest
{
    public required XAmzTargetGetDetectors XAmzTarget { get; init; }
}
