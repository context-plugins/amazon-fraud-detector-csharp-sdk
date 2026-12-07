using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Labels;

/// <summary>
/// The inputs of the PutLabel operation.
/// </summary>
public sealed record PutLabelOperationRequest
{
    public required XAmzTargetPutLabel XAmzTarget { get; init; }
}
