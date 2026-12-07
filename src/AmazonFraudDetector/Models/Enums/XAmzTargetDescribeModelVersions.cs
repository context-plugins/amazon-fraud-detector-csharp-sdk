using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeModelVersions>))]
public sealed class XAmzTargetDescribeModelVersions : OpenStringEnum<XAmzTargetDescribeModelVersions>
{
    private XAmzTargetDescribeModelVersions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeModelVersions AwsHawksNestServiceFacadeDescribeModelVersions = new(
        "AWSHawksNestServiceFacade.DescribeModelVersions");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDescribeModelVersions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDescribeModelVersions => onAwsHawksNestServiceFacadeDescribeModelVersions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDescribeModelVersions, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDescribeModelVersions) onAwsHawksNestServiceFacadeDescribeModelVersions();
        else otherwise(Value);
    }
}
