using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutEventType>))]
public sealed class XAmzTargetPutEventType : OpenStringEnum<XAmzTargetPutEventType>
{
    private XAmzTargetPutEventType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutEventType AwsHawksNestServiceFacadePutEventType = new(
        "AWSHawksNestServiceFacade.PutEventType");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutEventType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadePutEventType => onAwsHawksNestServiceFacadePutEventType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutEventType, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutEventType) onAwsHawksNestServiceFacadePutEventType();
        else otherwise(Value);
    }
}
