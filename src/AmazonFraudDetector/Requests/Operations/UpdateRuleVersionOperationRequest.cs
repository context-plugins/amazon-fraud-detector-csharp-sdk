using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRuleVersion operation.
/// </summary>
public sealed record UpdateRuleVersionOperationRequest
{
    public required XAmzTargetUpdateRuleVersion XAmzTarget { get; init; }
}
