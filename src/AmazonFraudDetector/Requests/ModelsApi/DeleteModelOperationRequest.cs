using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelsApi;

/// <summary>
/// The inputs of the DeleteModel operation.
/// </summary>
public sealed record DeleteModelOperationRequest
{
    public required XAmzTargetDeleteModel XAmzTarget { get; init; }
}
