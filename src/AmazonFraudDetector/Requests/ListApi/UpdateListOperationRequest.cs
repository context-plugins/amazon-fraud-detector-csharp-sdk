using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ListApi;

/// <summary>
/// The inputs of the UpdateList operation.
/// </summary>
public sealed record UpdateListOperationRequest
{
    public required XAmzTargetUpdateList XAmzTarget { get; init; }
}
