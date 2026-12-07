using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorDetectorVersionApi>))]
public sealed class XAmzTargetAmazonFraudDetectorDetectorVersionApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorDetectorVersionApi>
{
    private XAmzTargetAmazonFraudDetectorDetectorVersionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorDetectorVersionApi AwsHawksNestServiceFacadeCreateDetectorVersion = new(
        "AWSHawksNestServiceFacade.CreateDetectorVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateDetectorVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeCreateDetectorVersion => onAwsHawksNestServiceFacadeCreateDetectorVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateDetectorVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateDetectorVersion) onAwsHawksNestServiceFacadeCreateDetectorVersion();
        else otherwise(Value);
    }
}
