using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelsApi;

/// <summary>
/// The inputs of the CreateModel operation.
/// </summary>
public sealed record CreateModelOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorModelsApi XAmzTarget { get; init; }
}
