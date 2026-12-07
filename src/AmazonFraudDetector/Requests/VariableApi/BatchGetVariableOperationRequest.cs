using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.VariableApi;

/// <summary>
/// The inputs of the BatchGetVariable operation.
/// </summary>
public sealed record BatchGetVariableOperationRequest
{
    public required XAmzTargetBatchGetVariable XAmzTarget { get; init; }
}
