using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEventTypes>))]
public sealed class XAmzTargetGetEventTypes : OpenStringEnum<XAmzTargetGetEventTypes>
{
    private XAmzTargetGetEventTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEventTypes AwsHawksNestServiceFacadeGetEventTypes = new(
        "AWSHawksNestServiceFacade.GetEventTypes");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetEventTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetEventTypes => onAwsHawksNestServiceFacadeGetEventTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetEventTypes, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetEventTypes) onAwsHawksNestServiceFacadeGetEventTypes();
        else otherwise(Value);
    }
}
