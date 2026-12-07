using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateBatchImportJob>))]
public sealed class XAmzTargetCreateBatchImportJob : OpenStringEnum<XAmzTargetCreateBatchImportJob>
{
    private XAmzTargetCreateBatchImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateBatchImportJob AwsHawksNestServiceFacadeCreateBatchImportJob = new(
        "AWSHawksNestServiceFacade.CreateBatchImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateBatchImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeCreateBatchImportJob => onAwsHawksNestServiceFacadeCreateBatchImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateBatchImportJob, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateBatchImportJob) onAwsHawksNestServiceFacadeCreateBatchImportJob();
        else otherwise(Value);
    }
}
