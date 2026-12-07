using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchPredictionJob;

/// <summary>
/// The inputs of the CancelBatchPredictionJob operation.
/// </summary>
public sealed record CancelBatchPredictionJobOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorBatchPredictionJobApi XAmzTarget { get; init; }
}
