using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.OutcomeApi;

/// <summary>
/// The inputs of the PutOutcome operation.
/// </summary>
public sealed record PutOutcomeOperationRequest
{
    public required XAmzTargetPutOutcome XAmzTarget { get; init; }
}
