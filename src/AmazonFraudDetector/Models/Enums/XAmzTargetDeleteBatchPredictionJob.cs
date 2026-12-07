using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteBatchPredictionJob>))]
public sealed class XAmzTargetDeleteBatchPredictionJob : OpenStringEnum<XAmzTargetDeleteBatchPredictionJob>
{
    private XAmzTargetDeleteBatchPredictionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteBatchPredictionJob AwsHawksNestServiceFacadeDeleteBatchPredictionJob = new(
        "AWSHawksNestServiceFacade.DeleteBatchPredictionJob");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteBatchPredictionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDeleteBatchPredictionJob => onAwsHawksNestServiceFacadeDeleteBatchPredictionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteBatchPredictionJob, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeDeleteBatchPredictionJob) onAwsHawksNestServiceFacadeDeleteBatchPredictionJob();
        else otherwise(Value);
    }
}
