using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Labels;

/// <summary>
/// The inputs of the GetLabels operation.
/// </summary>
public sealed record GetLabelsOperationRequest
{
    public required XAmzTargetGetLabels XAmzTarget { get; init; }
}
