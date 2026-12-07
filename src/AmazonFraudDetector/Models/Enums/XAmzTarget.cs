using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AwsHawksNestServiceFacadeCancelBatchImportJob = new(
        "AWSHawksNestServiceFacade.CancelBatchImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCancelBatchImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeCancelBatchImportJob => onAwsHawksNestServiceFacadeCancelBatchImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCancelBatchImportJob, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCancelBatchImportJob) onAwsHawksNestServiceFacadeCancelBatchImportJob();
        else otherwise(Value);
    }
}
