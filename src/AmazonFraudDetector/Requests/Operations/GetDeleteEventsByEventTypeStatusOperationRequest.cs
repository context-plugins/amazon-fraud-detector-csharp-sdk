using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the GetDeleteEventsByEventTypeStatus operation.
/// </summary>
public sealed record GetDeleteEventsByEventTypeStatusOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorOperationsApi XAmzTarget { get; init; }
}
