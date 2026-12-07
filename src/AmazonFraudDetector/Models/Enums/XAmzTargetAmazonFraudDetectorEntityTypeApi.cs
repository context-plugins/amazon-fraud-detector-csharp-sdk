using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorEntityTypeApi>))]
public sealed class XAmzTargetAmazonFraudDetectorEntityTypeApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorEntityTypeApi>
{
    private XAmzTargetAmazonFraudDetectorEntityTypeApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorEntityTypeApi AwsHawksNestServiceFacadeDeleteEntityType = new(
        "AWSHawksNestServiceFacade.DeleteEntityType");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteEntityType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteEntityType => onAwsHawksNestServiceFacadeDeleteEntityType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteEntityType, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteEntityType) onAwsHawksNestServiceFacadeDeleteEntityType();
        else otherwise(Value);
    }
}
