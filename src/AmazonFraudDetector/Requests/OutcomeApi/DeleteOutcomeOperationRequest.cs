using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.OutcomeApi;

/// <summary>
/// The inputs of the DeleteOutcome operation.
/// </summary>
public sealed record DeleteOutcomeOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorOutcomeApi XAmzTarget { get; init; }
}
