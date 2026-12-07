using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorRulesApi>))]
public sealed class XAmzTargetAmazonFraudDetectorRulesApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorRulesApi>
{
    private XAmzTargetAmazonFraudDetectorRulesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorRulesApi AwsHawksNestServiceFacadeCreateRule = new(
        "AWSHawksNestServiceFacade.CreateRule");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeCreateRule => onAwsHawksNestServiceFacadeCreateRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateRule, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateRule) onAwsHawksNestServiceFacadeCreateRule();
        else otherwise(Value);
    }
}
