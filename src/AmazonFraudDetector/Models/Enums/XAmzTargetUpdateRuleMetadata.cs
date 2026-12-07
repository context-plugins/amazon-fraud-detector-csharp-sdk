using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRuleMetadata>))]
public sealed class XAmzTargetUpdateRuleMetadata : OpenStringEnum<XAmzTargetUpdateRuleMetadata>
{
    private XAmzTargetUpdateRuleMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRuleMetadata AwsHawksNestServiceFacadeUpdateRuleMetadata = new(
        "AWSHawksNestServiceFacade.UpdateRuleMetadata");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateRuleMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeUpdateRuleMetadata => onAwsHawksNestServiceFacadeUpdateRuleMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateRuleMetadata, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateRuleMetadata) onAwsHawksNestServiceFacadeUpdateRuleMetadata();
        else otherwise(Value);
    }
}
