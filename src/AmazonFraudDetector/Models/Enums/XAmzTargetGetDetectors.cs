using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDetectors>))]
public sealed class XAmzTargetGetDetectors : OpenStringEnum<XAmzTargetGetDetectors>
{
    private XAmzTargetGetDetectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDetectors AwsHawksNestServiceFacadeGetDetectors = new(
        "AWSHawksNestServiceFacade.GetDetectors");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetDetectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetDetectors => onAwsHawksNestServiceFacadeGetDetectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetDetectors, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetDetectors) onAwsHawksNestServiceFacadeGetDetectors();
        else otherwise(Value);
    }
}
