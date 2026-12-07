using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelVersionApi;

/// <summary>
/// The inputs of the UpdateModelVersion operation.
/// </summary>
public sealed record UpdateModelVersionOperationRequest
{
    public required XAmzTargetUpdateModelVersion XAmzTarget { get; init; }
}
