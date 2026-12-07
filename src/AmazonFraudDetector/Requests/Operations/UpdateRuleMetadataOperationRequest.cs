using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRuleMetadata operation.
/// </summary>
public sealed record UpdateRuleMetadataOperationRequest
{
    public required XAmzTargetUpdateRuleMetadata XAmzTarget { get; init; }
}
