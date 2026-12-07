using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateModelVersionStatus operation.
/// </summary>
public sealed record UpdateModelVersionStatusOperationRequest
{
    public required XAmzTargetUpdateModelVersionStatus XAmzTarget { get; init; }
}
