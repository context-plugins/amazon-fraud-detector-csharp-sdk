using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteModelVersion>))]
public sealed class XAmzTargetDeleteModelVersion : OpenStringEnum<XAmzTargetDeleteModelVersion>
{
    private XAmzTargetDeleteModelVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteModelVersion AwsHawksNestServiceFacadeDeleteModelVersion = new(
        "AWSHawksNestServiceFacade.DeleteModelVersion");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteModelVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDeleteModelVersion => onAwsHawksNestServiceFacadeDeleteModelVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteModelVersion, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteModelVersion) onAwsHawksNestServiceFacadeDeleteModelVersion();
        else otherwise(Value);
    }
}
