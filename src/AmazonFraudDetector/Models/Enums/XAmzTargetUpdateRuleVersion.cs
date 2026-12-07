using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRuleVersion>))]
public sealed class XAmzTargetUpdateRuleVersion : OpenStringEnum<XAmzTargetUpdateRuleVersion>
{
    private XAmzTargetUpdateRuleVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRuleVersion AwsHawksNestServiceFacadeUpdateRuleVersion = new(
        "AWSHawksNestServiceFacade.UpdateRuleVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateRuleVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeUpdateRuleVersion => onAwsHawksNestServiceFacadeUpdateRuleVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateRuleVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateRuleVersion) onAwsHawksNestServiceFacadeUpdateRuleVersion();
        else otherwise(Value);
    }
}
