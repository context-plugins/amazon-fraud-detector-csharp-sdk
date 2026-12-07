using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetOutcomes>))]
public sealed class XAmzTargetGetOutcomes : OpenStringEnum<XAmzTargetGetOutcomes>
{
    private XAmzTargetGetOutcomes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetOutcomes AwsHawksNestServiceFacadeGetOutcomes = new(
        "AWSHawksNestServiceFacade.GetOutcomes");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetOutcomes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetOutcomes => onAwsHawksNestServiceFacadeGetOutcomes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetOutcomes, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetOutcomes) onAwsHawksNestServiceFacadeGetOutcomes();
        else otherwise(Value);
    }
}
