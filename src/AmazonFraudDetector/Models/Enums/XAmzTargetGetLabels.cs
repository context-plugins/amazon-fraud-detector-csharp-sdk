using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLabels>))]
public sealed class XAmzTargetGetLabels : OpenStringEnum<XAmzTargetGetLabels>
{
    private XAmzTargetGetLabels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLabels AwsHawksNestServiceFacadeGetLabels = new(
        "AWSHawksNestServiceFacade.GetLabels");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetLabels,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetLabels => onAwsHawksNestServiceFacadeGetLabels(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetLabels, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetLabels) onAwsHawksNestServiceFacadeGetLabels();
        else otherwise(Value);
    }
}
