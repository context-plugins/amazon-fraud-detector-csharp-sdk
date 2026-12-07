using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventApi;

/// <summary>
/// The inputs of the SendEvent operation.
/// </summary>
public sealed record SendEventOperationRequest
{
    public required XAmzTargetSendEvent XAmzTarget { get; init; }
}
