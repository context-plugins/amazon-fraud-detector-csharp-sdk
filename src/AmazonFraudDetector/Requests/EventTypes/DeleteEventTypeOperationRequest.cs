using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventTypes;

/// <summary>
/// The inputs of the DeleteEventType operation.
/// </summary>
public sealed record DeleteEventTypeOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorEventTypesApi XAmzTarget { get; init; }
}
