using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorEventApi>))]
public sealed class XAmzTargetAmazonFraudDetectorEventApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorEventApi>
{
    private XAmzTargetAmazonFraudDetectorEventApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorEventApi AwsHawksNestServiceFacadeDeleteEvent = new(
        "AWSHawksNestServiceFacade.DeleteEvent");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteEvent => onAwsHawksNestServiceFacadeDeleteEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteEvent, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteEvent) onAwsHawksNestServiceFacadeDeleteEvent();
        else otherwise(Value);
    }
}
