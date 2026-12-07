using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetBatchPredictionJobs>))]
public sealed class XAmzTargetGetBatchPredictionJobs : OpenStringEnum<XAmzTargetGetBatchPredictionJobs>
{
    private XAmzTargetGetBatchPredictionJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetBatchPredictionJobs AwsHawksNestServiceFacadeGetBatchPredictionJobs = new(
        "AWSHawksNestServiceFacade.GetBatchPredictionJobs");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetBatchPredictionJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetBatchPredictionJobs => onAwsHawksNestServiceFacadeGetBatchPredictionJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetBatchPredictionJobs, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeGetBatchPredictionJobs) onAwsHawksNestServiceFacadeGetBatchPredictionJobs();
        else otherwise(Value);
    }
}
