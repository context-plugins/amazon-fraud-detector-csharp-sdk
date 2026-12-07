using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetExternalModels>))]
public sealed class XAmzTargetGetExternalModels : OpenStringEnum<XAmzTargetGetExternalModels>
{
    private XAmzTargetGetExternalModels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetExternalModels AwsHawksNestServiceFacadeGetExternalModels = new(
        "AWSHawksNestServiceFacade.GetExternalModels");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetExternalModels,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetExternalModels => onAwsHawksNestServiceFacadeGetExternalModels(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetExternalModels, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetExternalModels) onAwsHawksNestServiceFacadeGetExternalModels();
        else otherwise(Value);
    }
}
