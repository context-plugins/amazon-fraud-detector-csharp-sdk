using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.VariableApi;

/// <summary>
/// The inputs of the CreateVariable operation.
/// </summary>
public sealed record CreateVariableOperationRequest
{
    public required XAmzTargetCreateVariable XAmzTarget { get; init; }
}
