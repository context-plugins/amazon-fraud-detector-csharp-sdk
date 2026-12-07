using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetModelVersion>))]
public sealed class XAmzTargetGetModelVersion : OpenStringEnum<XAmzTargetGetModelVersion>
{
    private XAmzTargetGetModelVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetModelVersion AwsHawksNestServiceFacadeGetModelVersion = new(
        "AWSHawksNestServiceFacade.GetModelVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetModelVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetModelVersion => onAwsHawksNestServiceFacadeGetModelVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetModelVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetModelVersion) onAwsHawksNestServiceFacadeGetModelVersion();
        else otherwise(Value);
    }
}
