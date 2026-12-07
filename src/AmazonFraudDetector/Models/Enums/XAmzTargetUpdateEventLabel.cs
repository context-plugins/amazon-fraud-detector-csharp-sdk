using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEventLabel>))]
public sealed class XAmzTargetUpdateEventLabel : OpenStringEnum<XAmzTargetUpdateEventLabel>
{
    private XAmzTargetUpdateEventLabel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEventLabel AwsHawksNestServiceFacadeUpdateEventLabel = new(
        "AWSHawksNestServiceFacade.UpdateEventLabel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateEventLabel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeUpdateEventLabel => onAwsHawksNestServiceFacadeUpdateEventLabel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateEventLabel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateEventLabel) onAwsHawksNestServiceFacadeUpdateEventLabel();
        else otherwise(Value);
    }
}
