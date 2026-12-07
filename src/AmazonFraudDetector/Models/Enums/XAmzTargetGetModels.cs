using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetModels>))]
public sealed class XAmzTargetGetModels : OpenStringEnum<XAmzTargetGetModels>
{
    private XAmzTargetGetModels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetModels AwsHawksNestServiceFacadeGetModels = new(
        "AWSHawksNestServiceFacade.GetModels");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetModels,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetModels => onAwsHawksNestServiceFacadeGetModels(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetModels, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetModels) onAwsHawksNestServiceFacadeGetModels();
        else otherwise(Value);
    }
}
