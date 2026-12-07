using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorVariableApi>))]
public sealed class XAmzTargetAmazonFraudDetectorVariableApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorVariableApi>
{
    private XAmzTargetAmazonFraudDetectorVariableApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorVariableApi AwsHawksNestServiceFacadeBatchCreateVariable = new(
        "AWSHawksNestServiceFacade.BatchCreateVariable");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeBatchCreateVariable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeBatchCreateVariable => onAwsHawksNestServiceFacadeBatchCreateVariable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeBatchCreateVariable, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeBatchCreateVariable) onAwsHawksNestServiceFacadeBatchCreateVariable();
        else otherwise(Value);
    }
}
