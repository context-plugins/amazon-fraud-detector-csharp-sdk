using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Rules;

/// <summary>
/// The inputs of the DeleteRule operation.
/// </summary>
public sealed record DeleteRuleOperationRequest
{
    public required XAmzTargetDeleteRule XAmzTarget { get; init; }
}
