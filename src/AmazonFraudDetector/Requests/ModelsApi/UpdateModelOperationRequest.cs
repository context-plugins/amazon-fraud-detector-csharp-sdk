using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelsApi;

/// <summary>
/// The inputs of the UpdateModel operation.
/// </summary>
public sealed record UpdateModelOperationRequest
{
    public required XAmzTargetUpdateModel XAmzTarget { get; init; }
}
