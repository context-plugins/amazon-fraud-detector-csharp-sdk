using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutLabel>))]
public sealed class XAmzTargetPutLabel : OpenStringEnum<XAmzTargetPutLabel>
{
    private XAmzTargetPutLabel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutLabel AwsHawksNestServiceFacadePutLabel = new(
        "AWSHawksNestServiceFacade.PutLabel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutLabel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadePutLabel => onAwsHawksNestServiceFacadePutLabel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutLabel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutLabel) onAwsHawksNestServiceFacadePutLabel();
        else otherwise(Value);
    }
}
