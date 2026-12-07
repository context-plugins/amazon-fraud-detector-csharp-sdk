using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDetectorVersion>))]
public sealed class XAmzTargetDeleteDetectorVersion : OpenStringEnum<XAmzTargetDeleteDetectorVersion>
{
    private XAmzTargetDeleteDetectorVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDetectorVersion AwsHawksNestServiceFacadeDeleteDetectorVersion = new(
        "AWSHawksNestServiceFacade.DeleteDetectorVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteDetectorVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDeleteDetectorVersion => onAwsHawksNestServiceFacadeDeleteDetectorVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteDetectorVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteDetectorVersion) onAwsHawksNestServiceFacadeDeleteDetectorVersion();
        else otherwise(Value);
    }
}
