using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEventPredictions>))]
public sealed class XAmzTargetListEventPredictions : OpenStringEnum<XAmzTargetListEventPredictions>
{
    private XAmzTargetListEventPredictions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEventPredictions AwsHawksNestServiceFacadeListEventPredictions = new(
        "AWSHawksNestServiceFacade.ListEventPredictions");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeListEventPredictions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeListEventPredictions => onAwsHawksNestServiceFacadeListEventPredictions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeListEventPredictions, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeListEventPredictions) onAwsHawksNestServiceFacadeListEventPredictions();
        else otherwise(Value);
    }
}
