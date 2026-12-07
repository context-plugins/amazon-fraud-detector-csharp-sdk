using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutEntityType>))]
public sealed class XAmzTargetPutEntityType : OpenStringEnum<XAmzTargetPutEntityType>
{
    private XAmzTargetPutEntityType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutEntityType AwsHawksNestServiceFacadePutEntityType = new(
        "AWSHawksNestServiceFacade.PutEntityType");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutEntityType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadePutEntityType => onAwsHawksNestServiceFacadePutEntityType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutEntityType, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutEntityType) onAwsHawksNestServiceFacadePutEntityType();
        else otherwise(Value);
    }
}
