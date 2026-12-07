using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDetector>))]
public sealed class XAmzTargetDescribeDetector : OpenStringEnum<XAmzTargetDescribeDetector>
{
    private XAmzTargetDescribeDetector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDetector AwsHawksNestServiceFacadeDescribeDetector = new(
        "AWSHawksNestServiceFacade.DescribeDetector");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDescribeDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDescribeDetector => onAwsHawksNestServiceFacadeDescribeDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDescribeDetector, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDescribeDetector) onAwsHawksNestServiceFacadeDescribeDetector();
        else otherwise(Value);
    }
}
