using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelsApi;

/// <summary>
/// The inputs of the GetModels operation.
/// </summary>
public sealed record GetModelsOperationRequest
{
    public required XAmzTargetGetModels XAmzTarget { get; init; }
}
