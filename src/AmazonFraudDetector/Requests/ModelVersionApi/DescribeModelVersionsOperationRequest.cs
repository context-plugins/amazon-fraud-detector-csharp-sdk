using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.ModelVersionApi;

/// <summary>
/// The inputs of the DescribeModelVersions operation.
/// </summary>
public sealed record DescribeModelVersionsOperationRequest
{
    public required XAmzTargetDescribeModelVersions XAmzTarget { get; init; }
}
