using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ExternalModelApi;

/// <summary>
/// The inputs of the DeleteExternalModel operation.
/// </summary>
public sealed record DeleteExternalModelOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorExternalModelApi XAmzTarget { get; init; }
}
