using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.VariableApi;

/// <summary>
/// The inputs of the GetVariables operation.
/// </summary>
public sealed record GetVariablesOperationRequest
{
    public required XAmzTargetGetVariables XAmzTarget { get; init; }
}
