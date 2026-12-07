using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateBatchPredictionJob>))]
public sealed class XAmzTargetCreateBatchPredictionJob : OpenStringEnum<XAmzTargetCreateBatchPredictionJob>
{
    private XAmzTargetCreateBatchPredictionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateBatchPredictionJob AwsHawksNestServiceFacadeCreateBatchPredictionJob = new(
        "AWSHawksNestServiceFacade.CreateBatchPredictionJob");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateBatchPredictionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeCreateBatchPredictionJob => onAwsHawksNestServiceFacadeCreateBatchPredictionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateBatchPredictionJob, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeCreateBatchPredictionJob) onAwsHawksNestServiceFacadeCreateBatchPredictionJob();
        else otherwise(Value);
    }
}
