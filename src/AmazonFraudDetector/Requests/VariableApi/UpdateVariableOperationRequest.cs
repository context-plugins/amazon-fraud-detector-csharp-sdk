using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.VariableApi;

/// <summary>
/// The inputs of the UpdateVariable operation.
/// </summary>
public sealed record UpdateVariableOperationRequest
{
    public required XAmzTargetUpdateVariable XAmzTarget { get; init; }
}
