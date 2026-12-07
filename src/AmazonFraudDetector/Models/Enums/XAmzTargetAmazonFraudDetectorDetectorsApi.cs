using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorDetectorsApi>))]
public sealed class XAmzTargetAmazonFraudDetectorDetectorsApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorDetectorsApi>
{
    private XAmzTargetAmazonFraudDetectorDetectorsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorDetectorsApi AwsHawksNestServiceFacadeDeleteDetector = new(
        "AWSHawksNestServiceFacade.DeleteDetector");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteDetector => onAwsHawksNestServiceFacadeDeleteDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteDetector, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteDetector) onAwsHawksNestServiceFacadeDeleteDetector();
        else otherwise(Value);
    }
}
