using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventTypes;

/// <summary>
/// The inputs of the PutEventType operation.
/// </summary>
public sealed record PutEventTypeOperationRequest
{
    public required XAmzTargetPutEventType XAmzTarget { get; init; }
}
