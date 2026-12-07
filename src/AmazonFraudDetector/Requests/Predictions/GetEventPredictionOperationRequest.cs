using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Predictions;

/// <summary>
/// The inputs of the GetEventPrediction operation.
/// </summary>
public sealed record GetEventPredictionOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorPredictionsApi XAmzTarget { get; init; }
}
