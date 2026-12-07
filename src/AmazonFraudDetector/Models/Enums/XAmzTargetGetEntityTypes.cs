using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEntityTypes>))]
public sealed class XAmzTargetGetEntityTypes : OpenStringEnum<XAmzTargetGetEntityTypes>
{
    private XAmzTargetGetEntityTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEntityTypes AwsHawksNestServiceFacadeGetEntityTypes = new(
        "AWSHawksNestServiceFacade.GetEntityTypes");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetEntityTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetEntityTypes => onAwsHawksNestServiceFacadeGetEntityTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetEntityTypes, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetEntityTypes) onAwsHawksNestServiceFacadeGetEntityTypes();
        else otherwise(Value);
    }
}
