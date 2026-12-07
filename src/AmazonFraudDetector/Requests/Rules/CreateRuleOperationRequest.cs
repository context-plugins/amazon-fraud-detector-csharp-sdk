using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Rules;

/// <summary>
/// The inputs of the CreateRule operation.
/// </summary>
public sealed record CreateRuleOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorRulesApi XAmzTarget { get; init; }
}
