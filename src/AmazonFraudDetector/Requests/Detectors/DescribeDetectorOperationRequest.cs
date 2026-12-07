using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Detectors;

/// <summary>
/// The inputs of the DescribeDetector operation.
/// </summary>
public sealed record DescribeDetectorOperationRequest
{
    public required XAmzTargetDescribeDetector XAmzTarget { get; init; }
}
