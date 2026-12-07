using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchPredictionJob;

/// <summary>
/// The inputs of the GetBatchPredictionJobs operation.
/// </summary>
public sealed record GetBatchPredictionJobsOperationRequest
{
    public required XAmzTargetGetBatchPredictionJobs XAmzTarget { get; init; }
}
