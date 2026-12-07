using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDetectorVersion>))]
public sealed class XAmzTargetGetDetectorVersion : OpenStringEnum<XAmzTargetGetDetectorVersion>
{
    private XAmzTargetGetDetectorVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDetectorVersion AwsHawksNestServiceFacadeGetDetectorVersion = new(
        "AWSHawksNestServiceFacade.GetDetectorVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetDetectorVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetDetectorVersion => onAwsHawksNestServiceFacadeGetDetectorVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetDetectorVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetDetectorVersion) onAwsHawksNestServiceFacadeGetDetectorVersion();
        else otherwise(Value);
    }
}
