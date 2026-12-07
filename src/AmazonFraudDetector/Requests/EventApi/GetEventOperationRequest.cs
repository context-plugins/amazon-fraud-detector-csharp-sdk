using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventApi;

/// <summary>
/// The inputs of the GetEvent operation.
/// </summary>
public sealed record GetEventOperationRequest
{
    public required XAmzTargetGetEvent XAmzTarget { get; init; }
}
