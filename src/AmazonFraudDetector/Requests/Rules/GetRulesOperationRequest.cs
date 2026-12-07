using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Rules;

/// <summary>
/// The inputs of the GetRules operation.
/// </summary>
public sealed record GetRulesOperationRequest
{
    public required XAmzTargetGetRules XAmzTarget { get; init; }
}
