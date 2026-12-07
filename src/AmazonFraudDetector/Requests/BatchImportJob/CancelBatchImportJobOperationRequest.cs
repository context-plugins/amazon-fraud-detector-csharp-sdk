using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.BatchImportJob;

/// <summary>
/// The inputs of the CancelBatchImportJob operation.
/// </summary>
public sealed record CancelBatchImportJobOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
