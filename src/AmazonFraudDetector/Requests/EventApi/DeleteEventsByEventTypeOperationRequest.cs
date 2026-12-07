using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventApi;

/// <summary>
/// The inputs of the DeleteEventsByEventType operation.
/// </summary>
public sealed record DeleteEventsByEventTypeOperationRequest
{
    public required XAmzTargetDeleteEventsByEventType XAmzTarget { get; init; }
}
