using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateModelVersion>))]
public sealed class XAmzTargetUpdateModelVersion : OpenStringEnum<XAmzTargetUpdateModelVersion>
{
    private XAmzTargetUpdateModelVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateModelVersion AwsHawksNestServiceFacadeUpdateModelVersion = new(
        "AWSHawksNestServiceFacade.UpdateModelVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateModelVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeUpdateModelVersion => onAwsHawksNestServiceFacadeUpdateModelVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateModelVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateModelVersion) onAwsHawksNestServiceFacadeUpdateModelVersion();
        else otherwise(Value);
    }
}
