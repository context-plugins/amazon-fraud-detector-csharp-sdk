using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelVersionApi;

/// <summary>
/// The inputs of the DeleteModelVersion operation.
/// </summary>
public sealed record DeleteModelVersionOperationRequest
{
    public required XAmzTargetDeleteModelVersion XAmzTarget { get; init; }
}
