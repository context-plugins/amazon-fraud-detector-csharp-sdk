using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.OutcomeApi;

/// <summary>
/// The inputs of the GetOutcomes operation.
/// </summary>
public sealed record GetOutcomesOperationRequest
{
    public required XAmzTargetGetOutcomes XAmzTarget { get; init; }
}
