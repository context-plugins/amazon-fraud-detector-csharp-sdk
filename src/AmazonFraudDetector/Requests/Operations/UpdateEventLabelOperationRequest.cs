using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateEventLabel operation.
/// </summary>
public sealed record UpdateEventLabelOperationRequest
{
    public required XAmzTargetUpdateEventLabel XAmzTarget { get; init; }
}
