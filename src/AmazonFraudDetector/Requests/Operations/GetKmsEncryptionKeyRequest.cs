using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Requests.Operations;

/// <summary>
/// The inputs of the GetKmsEncryptionKey operation.
/// </summary>
public sealed record GetKmsEncryptionKeyRequest
{
    public required XAmzTargetGetKmsEncryptionKey XAmzTarget { get; init; }
}
