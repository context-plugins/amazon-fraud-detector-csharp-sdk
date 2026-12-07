using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetBatchImportJobs>))]
public sealed class XAmzTargetGetBatchImportJobs : OpenStringEnum<XAmzTargetGetBatchImportJobs>
{
    private XAmzTargetGetBatchImportJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetBatchImportJobs AwsHawksNestServiceFacadeGetBatchImportJobs = new(
        "AWSHawksNestServiceFacade.GetBatchImportJobs");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetBatchImportJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeGetBatchImportJobs => onAwsHawksNestServiceFacadeGetBatchImportJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetBatchImportJobs, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetBatchImportJobs) onAwsHawksNestServiceFacadeGetBatchImportJobs();
        else otherwise(Value);
    }
}
