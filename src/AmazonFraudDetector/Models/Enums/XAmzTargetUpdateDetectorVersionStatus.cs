using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDetectorVersionStatus>))]
public sealed class XAmzTargetUpdateDetectorVersionStatus : OpenStringEnum<XAmzTargetUpdateDetectorVersionStatus>
{
    private XAmzTargetUpdateDetectorVersionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDetectorVersionStatus AwsHawksNestServiceFacadeUpdateDetectorVersionStatus = new(
        "AWSHawksNestServiceFacade.UpdateDetectorVersionStatus");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateDetectorVersionStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeUpdateDetectorVersionStatus => onAwsHawksNestServiceFacadeUpdateDetectorVersionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateDetectorVersionStatus, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeUpdateDetectorVersionStatus) onAwsHawksNestServiceFacadeUpdateDetectorVersionStatus();
        else otherwise(Value);
    }
}
