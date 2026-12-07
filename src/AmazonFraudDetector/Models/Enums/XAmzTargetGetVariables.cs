using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetVariables>))]
public sealed class XAmzTargetGetVariables : OpenStringEnum<XAmzTargetGetVariables>
{
    private XAmzTargetGetVariables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetVariables AwsHawksNestServiceFacadeGetVariables = new(
        "AWSHawksNestServiceFacade.GetVariables");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetVariables,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetVariables => onAwsHawksNestServiceFacadeGetVariables(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetVariables, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetVariables) onAwsHawksNestServiceFacadeGetVariables();
        else otherwise(Value);
    }
}
