using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelVersionApi;

/// <summary>
/// The inputs of the CreateModelVersion operation.
/// </summary>
public sealed record CreateModelVersionOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorModelVersionApi XAmzTarget { get; init; }
}
