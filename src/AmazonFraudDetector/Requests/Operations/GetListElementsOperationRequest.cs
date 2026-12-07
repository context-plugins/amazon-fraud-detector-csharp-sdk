using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the GetListElements operation.
/// </summary>
public sealed record GetListElementsOperationRequest
{
    public required XAmzTargetGetListElements XAmzTarget { get; init; }
}
