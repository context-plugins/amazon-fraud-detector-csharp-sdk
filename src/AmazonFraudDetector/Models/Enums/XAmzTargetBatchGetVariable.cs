using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetVariable>))]
public sealed class XAmzTargetBatchGetVariable : OpenStringEnum<XAmzTargetBatchGetVariable>
{
    private XAmzTargetBatchGetVariable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetVariable AwsHawksNestServiceFacadeBatchGetVariable = new(
        "AWSHawksNestServiceFacade.BatchGetVariable");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeBatchGetVariable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeBatchGetVariable => onAwsHawksNestServiceFacadeBatchGetVariable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeBatchGetVariable, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeBatchGetVariable) onAwsHawksNestServiceFacadeBatchGetVariable();
        else otherwise(Value);
    }
}
