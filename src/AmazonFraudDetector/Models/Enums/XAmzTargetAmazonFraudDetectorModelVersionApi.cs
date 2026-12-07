using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorModelVersionApi>))]
public sealed class XAmzTargetAmazonFraudDetectorModelVersionApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorModelVersionApi>
{
    private XAmzTargetAmazonFraudDetectorModelVersionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorModelVersionApi AwsHawksNestServiceFacadeCreateModelVersion = new(
        "AWSHawksNestServiceFacade.CreateModelVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateModelVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeCreateModelVersion => onAwsHawksNestServiceFacadeCreateModelVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateModelVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateModelVersion) onAwsHawksNestServiceFacadeCreateModelVersion();
        else otherwise(Value);
    }
}
