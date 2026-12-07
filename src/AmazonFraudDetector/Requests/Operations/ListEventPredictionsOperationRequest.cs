using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the ListEventPredictions operation.
/// </summary>
public sealed record ListEventPredictionsOperationRequest
{
    public required XAmzTargetListEventPredictions XAmzTarget { get; init; }
}
