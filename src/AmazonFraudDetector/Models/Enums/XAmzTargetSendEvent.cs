using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSendEvent>))]
public sealed class XAmzTargetSendEvent : OpenStringEnum<XAmzTargetSendEvent>
{
    private XAmzTargetSendEvent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSendEvent AwsHawksNestServiceFacadeSendEvent = new(
        "AWSHawksNestServiceFacade.SendEvent");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeSendEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeSendEvent => onAwsHawksNestServiceFacadeSendEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeSendEvent, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeSendEvent) onAwsHawksNestServiceFacadeSendEvent();
        else otherwise(Value);
    }
}
