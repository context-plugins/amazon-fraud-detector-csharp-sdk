using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorOperationsApi>))]
public sealed class XAmzTargetAmazonFraudDetectorOperationsApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorOperationsApi>
{
    private XAmzTargetAmazonFraudDetectorOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorOperationsApi AwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus = new(
        "AWSHawksNestServiceFacade.GetDeleteEventsByEventTypeStatus");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus => onAwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus) onAwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus();
        else otherwise(Value);
    }
}
