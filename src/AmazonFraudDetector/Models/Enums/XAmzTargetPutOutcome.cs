using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutOutcome>))]
public sealed class XAmzTargetPutOutcome : OpenStringEnum<XAmzTargetPutOutcome>
{
    private XAmzTargetPutOutcome(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutOutcome AwsHawksNestServiceFacadePutOutcome = new(
        "AWSHawksNestServiceFacade.PutOutcome");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutOutcome,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadePutOutcome => onAwsHawksNestServiceFacadePutOutcome(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutOutcome, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutOutcome) onAwsHawksNestServiceFacadePutOutcome();
        else otherwise(Value);
    }
}
