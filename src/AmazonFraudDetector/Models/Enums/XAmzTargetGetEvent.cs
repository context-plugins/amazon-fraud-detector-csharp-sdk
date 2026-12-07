using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEvent>))]
public sealed class XAmzTargetGetEvent : OpenStringEnum<XAmzTargetGetEvent>
{
    private XAmzTargetGetEvent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEvent AwsHawksNestServiceFacadeGetEvent = new(
        "AWSHawksNestServiceFacade.GetEvent");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetEvent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetEvent => onAwsHawksNestServiceFacadeGetEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetEvent, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetEvent) onAwsHawksNestServiceFacadeGetEvent();
        else otherwise(Value);
    }
}
