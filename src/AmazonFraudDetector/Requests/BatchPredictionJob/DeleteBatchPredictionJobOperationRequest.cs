using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchPredictionJob;

/// <summary>
/// The inputs of the DeleteBatchPredictionJob operation.
/// </summary>
public sealed record DeleteBatchPredictionJobOperationRequest
{
    public required XAmzTargetDeleteBatchPredictionJob XAmzTarget { get; init; }
}
