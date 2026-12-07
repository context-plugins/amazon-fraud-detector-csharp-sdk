using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EntityTypeApi;

/// <summary>
/// The inputs of the DeleteEntityType operation.
/// </summary>
public sealed record DeleteEntityTypeOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorEntityTypeApi XAmzTarget { get; init; }
}
