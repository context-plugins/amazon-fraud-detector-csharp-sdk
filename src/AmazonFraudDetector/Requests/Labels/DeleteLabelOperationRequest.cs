using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Labels;

/// <summary>
/// The inputs of the DeleteLabel operation.
/// </summary>
public sealed record DeleteLabelOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorLabelsApi XAmzTarget { get; init; }
}
