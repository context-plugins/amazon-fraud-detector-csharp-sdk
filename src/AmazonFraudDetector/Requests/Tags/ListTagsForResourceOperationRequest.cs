using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    public required XAmzTargetAmazonFraudDetectorTagsApi XAmzTarget { get; init; }
}
