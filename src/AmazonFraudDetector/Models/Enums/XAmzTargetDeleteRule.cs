using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteRule>))]
public sealed class XAmzTargetDeleteRule : OpenStringEnum<XAmzTargetDeleteRule>
{
    private XAmzTargetDeleteRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteRule AwsHawksNestServiceFacadeDeleteRule = new(
        "AWSHawksNestServiceFacade.DeleteRule");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteRule => onAwsHawksNestServiceFacadeDeleteRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteRule, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteRule) onAwsHawksNestServiceFacadeDeleteRule();
        else otherwise(Value);
    }
}
