using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateDetectorVersionStatus operation.
/// </summary>
public sealed record UpdateDetectorVersionStatusOperationRequest
{
    public required XAmzTargetUpdateDetectorVersionStatus XAmzTarget { get; init; }
}
