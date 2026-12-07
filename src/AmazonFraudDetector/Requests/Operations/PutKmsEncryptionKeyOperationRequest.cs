using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the PutKmsEncryptionKey operation.
/// </summary>
public sealed record PutKmsEncryptionKeyOperationRequest
{
    public required XAmzTargetPutKmsEncryptionKey XAmzTarget { get; init; }
}
