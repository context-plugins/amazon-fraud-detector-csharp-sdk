using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.VariableApi;

/// <summary>
/// The inputs of the DeleteVariable operation.
/// </summary>
public sealed record DeleteVariableOperationRequest
{
    public required XAmzTargetDeleteVariable XAmzTarget { get; init; }
}
