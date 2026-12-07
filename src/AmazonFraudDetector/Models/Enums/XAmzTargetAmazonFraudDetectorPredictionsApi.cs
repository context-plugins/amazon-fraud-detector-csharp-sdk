using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorPredictionsApi>))]
public sealed class XAmzTargetAmazonFraudDetectorPredictionsApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorPredictionsApi>
{
    private XAmzTargetAmazonFraudDetectorPredictionsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorPredictionsApi AwsHawksNestServiceFacadeGetEventPrediction = new(
        "AWSHawksNestServiceFacade.GetEventPrediction");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetEventPrediction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetEventPrediction => onAwsHawksNestServiceFacadeGetEventPrediction(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetEventPrediction, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetEventPrediction) onAwsHawksNestServiceFacadeGetEventPrediction();
        else otherwise(Value);
    }
}
