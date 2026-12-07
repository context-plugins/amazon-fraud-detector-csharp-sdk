using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorBatchPredictionJobApi>))]
public sealed class XAmzTargetAmazonFraudDetectorBatchPredictionJobApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorBatchPredictionJobApi>
{
    private XAmzTargetAmazonFraudDetectorBatchPredictionJobApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorBatchPredictionJobApi AwsHawksNestServiceFacadeCancelBatchPredictionJob = new(
        "AWSHawksNestServiceFacade.CancelBatchPredictionJob");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCancelBatchPredictionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeCancelBatchPredictionJob => onAwsHawksNestServiceFacadeCancelBatchPredictionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCancelBatchPredictionJob, Action<string> otherwise)
    {
        if (this ==
            AwsHawksNestServiceFacadeCancelBatchPredictionJob) onAwsHawksNestServiceFacadeCancelBatchPredictionJob();
        else otherwise(Value);
    }
}
