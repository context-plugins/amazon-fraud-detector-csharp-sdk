using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceOperationRequest
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
