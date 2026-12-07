using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ExternalModelApi;

/// <summary>
/// The inputs of the PutExternalModel operation.
/// </summary>
public sealed record PutExternalModelOperationRequest
{
    public required XAmzTargetPutExternalModel XAmzTarget { get; init; }
}
