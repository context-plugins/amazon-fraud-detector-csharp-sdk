using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRules>))]
public sealed class XAmzTargetGetRules : OpenStringEnum<XAmzTargetGetRules>
{
    private XAmzTargetGetRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRules AwsHawksNestServiceFacadeGetRules = new(
        "AWSHawksNestServiceFacade.GetRules");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetRules, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetRules => onAwsHawksNestServiceFacadeGetRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetRules, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetRules) onAwsHawksNestServiceFacadeGetRules();
        else otherwise(Value);
    }
}
