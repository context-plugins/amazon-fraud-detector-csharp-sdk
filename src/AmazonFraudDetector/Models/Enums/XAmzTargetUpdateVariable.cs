using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateVariable>))]
public sealed class XAmzTargetUpdateVariable : OpenStringEnum<XAmzTargetUpdateVariable>
{
    private XAmzTargetUpdateVariable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateVariable AwsHawksNestServiceFacadeUpdateVariable = new(
        "AWSHawksNestServiceFacade.UpdateVariable");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateVariable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeUpdateVariable => onAwsHawksNestServiceFacadeUpdateVariable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateVariable, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateVariable) onAwsHawksNestServiceFacadeUpdateVariable();
        else otherwise(Value);
    }
}
