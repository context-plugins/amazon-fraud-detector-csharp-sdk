using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEventPredictionMetadata>))]
public sealed class XAmzTargetGetEventPredictionMetadata : OpenStringEnum<XAmzTargetGetEventPredictionMetadata>
{
    private XAmzTargetGetEventPredictionMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEventPredictionMetadata AwsHawksNestServiceFacadeGetEventPredictionMetadata = new(
        "AWSHawksNestServiceFacade.GetEventPredictionMetadata");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetEventPredictionMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetEventPredictionMetadata => onAwsHawksNestServiceFacadeGetEventPredictionMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetEventPredictionMetadata, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeGetEventPredictionMetadata) onAwsHawksNestServiceFacadeGetEventPredictionMetadata();
        else otherwise(Value);
    }
}
