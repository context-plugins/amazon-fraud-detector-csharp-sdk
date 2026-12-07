using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateVariable>))]
public sealed class XAmzTargetCreateVariable : OpenStringEnum<XAmzTargetCreateVariable>
{
    private XAmzTargetCreateVariable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateVariable AwsHawksNestServiceFacadeCreateVariable = new(
        "AWSHawksNestServiceFacade.CreateVariable");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateVariable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeCreateVariable => onAwsHawksNestServiceFacadeCreateVariable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateVariable, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateVariable) onAwsHawksNestServiceFacadeCreateVariable();
        else otherwise(Value);
    }
}
