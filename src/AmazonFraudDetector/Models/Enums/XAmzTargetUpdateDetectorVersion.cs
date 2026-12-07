using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDetectorVersion>))]
public sealed class XAmzTargetUpdateDetectorVersion : OpenStringEnum<XAmzTargetUpdateDetectorVersion>
{
    private XAmzTargetUpdateDetectorVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDetectorVersion AwsHawksNestServiceFacadeUpdateDetectorVersion = new(
        "AWSHawksNestServiceFacade.UpdateDetectorVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateDetectorVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeUpdateDetectorVersion => onAwsHawksNestServiceFacadeUpdateDetectorVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateDetectorVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateDetectorVersion) onAwsHawksNestServiceFacadeUpdateDetectorVersion();
        else otherwise(Value);
    }
}
