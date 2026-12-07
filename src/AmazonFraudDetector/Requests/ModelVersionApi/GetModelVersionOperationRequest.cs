using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelVersionApi;

/// <summary>
/// The inputs of the GetModelVersion operation.
/// </summary>
public sealed record GetModelVersionOperationRequest
{
    public required XAmzTargetGetModelVersion XAmzTarget { get; init; }
}
