using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the GetEventPredictionMetadata operation.
/// </summary>
public sealed record GetEventPredictionMetadataOperationRequest
{
    public required XAmzTargetGetEventPredictionMetadata XAmzTarget { get; init; }
}
