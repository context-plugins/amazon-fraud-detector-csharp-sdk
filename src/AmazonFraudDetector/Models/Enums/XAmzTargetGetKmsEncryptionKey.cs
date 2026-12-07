using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetKmsEncryptionKey>))]
public sealed class XAmzTargetGetKmsEncryptionKey : OpenStringEnum<XAmzTargetGetKmsEncryptionKey>
{
    private XAmzTargetGetKmsEncryptionKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetKmsEncryptionKey AwsHawksNestServiceFacadeGetKmsEncryptionKey = new(
        "AWSHawksNestServiceFacade.GetKMSEncryptionKey");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetKmsEncryptionKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetKmsEncryptionKey => onAwsHawksNestServiceFacadeGetKmsEncryptionKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetKmsEncryptionKey, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetKmsEncryptionKey) onAwsHawksNestServiceFacadeGetKmsEncryptionKey();
        else otherwise(Value);
    }
}
