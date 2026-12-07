using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteVariable>))]
public sealed class XAmzTargetDeleteVariable : OpenStringEnum<XAmzTargetDeleteVariable>
{
    private XAmzTargetDeleteVariable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteVariable AwsHawksNestServiceFacadeDeleteVariable = new(
        "AWSHawksNestServiceFacade.DeleteVariable");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteVariable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteVariable => onAwsHawksNestServiceFacadeDeleteVariable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteVariable, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteVariable) onAwsHawksNestServiceFacadeDeleteVariable();
        else otherwise(Value);
    }
}
