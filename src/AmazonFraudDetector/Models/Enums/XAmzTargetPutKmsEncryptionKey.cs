using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutKmsEncryptionKey>))]
public sealed class XAmzTargetPutKmsEncryptionKey : OpenStringEnum<XAmzTargetPutKmsEncryptionKey>
{
    private XAmzTargetPutKmsEncryptionKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutKmsEncryptionKey AwsHawksNestServiceFacadePutKmsEncryptionKey = new(
        "AWSHawksNestServiceFacade.PutKMSEncryptionKey");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutKmsEncryptionKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadePutKmsEncryptionKey => onAwsHawksNestServiceFacadePutKmsEncryptionKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutKmsEncryptionKey, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutKmsEncryptionKey) onAwsHawksNestServiceFacadePutKmsEncryptionKey();
        else otherwise(Value);
    }
}
