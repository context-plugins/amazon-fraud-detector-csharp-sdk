using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDetectorVersionMetadata>))]
public sealed class XAmzTargetUpdateDetectorVersionMetadata : OpenStringEnum<XAmzTargetUpdateDetectorVersionMetadata>
{
    private XAmzTargetUpdateDetectorVersionMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDetectorVersionMetadata AwsHawksNestServiceFacadeUpdateDetectorVersionMetadata = new(
        "AWSHawksNestServiceFacade.UpdateDetectorVersionMetadata");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateDetectorVersionMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeUpdateDetectorVersionMetadata => onAwsHawksNestServiceFacadeUpdateDetectorVersionMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateDetectorVersionMetadata, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeUpdateDetectorVersionMetadata) onAwsHawksNestServiceFacadeUpdateDetectorVersionMetadata();
        else otherwise(Value);
    }
}
