using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteBatchImportJob>))]
public sealed class XAmzTargetDeleteBatchImportJob : OpenStringEnum<XAmzTargetDeleteBatchImportJob>
{
    private XAmzTargetDeleteBatchImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteBatchImportJob AwsHawksNestServiceFacadeDeleteBatchImportJob = new(
        "AWSHawksNestServiceFacade.DeleteBatchImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteBatchImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDeleteBatchImportJob => onAwsHawksNestServiceFacadeDeleteBatchImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteBatchImportJob, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteBatchImportJob) onAwsHawksNestServiceFacadeDeleteBatchImportJob();
        else otherwise(Value);
    }
}
