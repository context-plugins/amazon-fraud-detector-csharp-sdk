using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorListApi>))]
public sealed class XAmzTargetAmazonFraudDetectorListApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorListApi>
{
    private XAmzTargetAmazonFraudDetectorListApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorListApi AwsHawksNestServiceFacadeCreateList = new(
        "AWSHawksNestServiceFacade.CreateList");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeCreateList => onAwsHawksNestServiceFacadeCreateList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateList, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateList) onAwsHawksNestServiceFacadeCreateList();
        else otherwise(Value);
    }
}
