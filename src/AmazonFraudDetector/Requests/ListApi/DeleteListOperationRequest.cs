using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ListApi;

/// <summary>
/// The inputs of the DeleteList operation.
/// </summary>
public sealed record DeleteListOperationRequest
{
    public required XAmzTargetDeleteList XAmzTarget { get; init; }
}
