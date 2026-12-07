using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorEventTypesApi>))]
public sealed class XAmzTargetAmazonFraudDetectorEventTypesApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorEventTypesApi>
{
    private XAmzTargetAmazonFraudDetectorEventTypesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorEventTypesApi AwsHawksNestServiceFacadeDeleteEventType = new(
        "AWSHawksNestServiceFacade.DeleteEventType");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteEventType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteEventType => onAwsHawksNestServiceFacadeDeleteEventType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteEventType, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteEventType) onAwsHawksNestServiceFacadeDeleteEventType();
        else otherwise(Value);
    }
}
