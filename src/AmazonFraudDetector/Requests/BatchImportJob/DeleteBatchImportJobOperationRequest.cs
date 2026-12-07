using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchImportJob;

/// <summary>
/// The inputs of the DeleteBatchImportJob operation.
/// </summary>
public sealed record DeleteBatchImportJobOperationRequest
{
    public required XAmzTargetDeleteBatchImportJob XAmzTarget { get; init; }
}
