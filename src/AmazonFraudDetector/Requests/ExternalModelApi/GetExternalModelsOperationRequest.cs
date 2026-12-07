using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ExternalModelApi;

/// <summary>
/// The inputs of the GetExternalModels operation.
/// </summary>
public sealed record GetExternalModelsOperationRequest
{
    public required XAmzTargetGetExternalModels XAmzTarget { get; init; }
}
