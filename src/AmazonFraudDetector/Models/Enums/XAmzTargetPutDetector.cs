using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDetector>))]
public sealed class XAmzTargetPutDetector : OpenStringEnum<XAmzTargetPutDetector>
{
    private XAmzTargetPutDetector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDetector AwsHawksNestServiceFacadePutDetector = new(
        "AWSHawksNestServiceFacade.PutDetector");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadePutDetector => onAwsHawksNestServiceFacadePutDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutDetector, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutDetector) onAwsHawksNestServiceFacadePutDetector();
        else otherwise(Value);
    }
}
