using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEventsByEventType>))]
public sealed class XAmzTargetDeleteEventsByEventType : OpenStringEnum<XAmzTargetDeleteEventsByEventType>
{
    private XAmzTargetDeleteEventsByEventType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEventsByEventType AwsHawksNestServiceFacadeDeleteEventsByEventType = new(
        "AWSHawksNestServiceFacade.DeleteEventsByEventType");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteEventsByEventType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDeleteEventsByEventType => onAwsHawksNestServiceFacadeDeleteEventsByEventType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteEventsByEventType, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeDeleteEventsByEventType) onAwsHawksNestServiceFacadeDeleteEventsByEventType();
        else otherwise(Value);
    }
}
