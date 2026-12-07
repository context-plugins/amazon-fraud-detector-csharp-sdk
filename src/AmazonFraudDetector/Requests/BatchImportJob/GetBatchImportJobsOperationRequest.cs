using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchImportJob;

/// <summary>
/// The inputs of the GetBatchImportJobs operation.
/// </summary>
public sealed record GetBatchImportJobsOperationRequest
{
    public required XAmzTargetGetBatchImportJobs XAmzTarget { get; init; }
}
