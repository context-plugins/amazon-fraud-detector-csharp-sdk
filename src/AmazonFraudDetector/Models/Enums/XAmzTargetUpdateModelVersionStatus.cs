using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateModelVersionStatus>))]
public sealed class XAmzTargetUpdateModelVersionStatus : OpenStringEnum<XAmzTargetUpdateModelVersionStatus>
{
    private XAmzTargetUpdateModelVersionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateModelVersionStatus AwsHawksNestServiceFacadeUpdateModelVersionStatus = new(
        "AWSHawksNestServiceFacade.UpdateModelVersionStatus");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateModelVersionStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeUpdateModelVersionStatus => onAwsHawksNestServiceFacadeUpdateModelVersionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateModelVersionStatus, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeUpdateModelVersionStatus) onAwsHawksNestServiceFacadeUpdateModelVersionStatus();
        else otherwise(Value);
    }
}
