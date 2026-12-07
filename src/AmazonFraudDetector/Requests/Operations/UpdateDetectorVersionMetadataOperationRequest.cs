using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateDetectorVersionMetadata operation.
/// </summary>
public sealed record UpdateDetectorVersionMetadataOperationRequest
{
    public required XAmzTargetUpdateDetectorVersionMetadata XAmzTarget { get; init; }
}
