using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EntityTypeApi;

/// <summary>
/// The inputs of the GetEntityTypes operation.
/// </summary>
public sealed record GetEntityTypesOperationRequest
{
    public required XAmzTargetGetEntityTypes XAmzTarget { get; init; }
}
