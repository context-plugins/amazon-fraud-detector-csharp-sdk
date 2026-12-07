using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EventTypes;

/// <summary>
/// The inputs of the GetEventTypes operation.
/// </summary>
public sealed record GetEventTypesOperationRequest
{
    public required XAmzTargetGetEventTypes XAmzTarget { get; init; }
}
