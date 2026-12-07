using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorOutcomeApi>))]
public sealed class XAmzTargetAmazonFraudDetectorOutcomeApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorOutcomeApi>
{
    private XAmzTargetAmazonFraudDetectorOutcomeApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorOutcomeApi AwsHawksNestServiceFacadeDeleteOutcome = new(
        "AWSHawksNestServiceFacade.DeleteOutcome");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteOutcome,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteOutcome => onAwsHawksNestServiceFacadeDeleteOutcome(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteOutcome, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteOutcome) onAwsHawksNestServiceFacadeDeleteOutcome();
        else otherwise(Value);
    }
}
