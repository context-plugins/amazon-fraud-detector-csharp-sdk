using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchImportJob;

/// <summary>
/// The inputs of the CreateBatchImportJob operation.
/// </summary>
public sealed record CreateBatchImportJobOperationRequest
{
    public required XAmzTargetCreateBatchImportJob XAmzTarget { get; init; }
}
