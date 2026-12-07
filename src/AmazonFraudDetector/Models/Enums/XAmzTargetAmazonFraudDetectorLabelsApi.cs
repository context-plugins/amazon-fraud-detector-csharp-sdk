using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorLabelsApi>))]
public sealed class XAmzTargetAmazonFraudDetectorLabelsApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorLabelsApi>
{
    private XAmzTargetAmazonFraudDetectorLabelsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorLabelsApi AwsHawksNestServiceFacadeDeleteLabel = new(
        "AWSHawksNestServiceFacade.DeleteLabel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteLabel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteLabel => onAwsHawksNestServiceFacadeDeleteLabel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteLabel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteLabel) onAwsHawksNestServiceFacadeDeleteLabel();
        else otherwise(Value);
    }
}
