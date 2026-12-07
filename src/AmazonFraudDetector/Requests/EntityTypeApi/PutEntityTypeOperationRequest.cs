using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.EntityTypeApi;

/// <summary>
/// The inputs of the PutEntityType operation.
/// </summary>
public sealed record PutEntityTypeOperationRequest
{
    public required XAmzTargetPutEntityType XAmzTarget { get; init; }
}
