using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ListApi;

/// <summary>
/// The inputs of the CreateList operation.
/// </summary>
public sealed record CreateListOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorListApi XAmzTarget { get; init; }
}
