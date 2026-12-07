using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the GetListsMetadata operation.
/// </summary>
public sealed record GetListsMetadataOperationRequest
{
    public required XAmzTargetGetListsMetadata XAmzTarget { get; init; }
}
