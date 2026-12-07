using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchPredictionJob;

/// <summary>
/// The inputs of the CreateBatchPredictionJob operation.
/// </summary>
public sealed record CreateBatchPredictionJobOperationRequest
{
    public required XAmzTargetCreateBatchPredictionJob XAmzTarget { get; init; }
}
