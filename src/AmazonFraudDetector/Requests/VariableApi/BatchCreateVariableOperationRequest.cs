using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.VariableApi;

/// <summary>
/// The inputs of the BatchCreateVariable operation.
/// </summary>
public sealed record BatchCreateVariableOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorVariableApi XAmzTarget { get; init; }
}
