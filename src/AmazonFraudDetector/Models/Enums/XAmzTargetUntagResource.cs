using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AwsHawksNestServiceFacadeUntagResource = new(
        "AWSHawksNestServiceFacade.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeUntagResource => onAwsHawksNestServiceFacadeUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUntagResource, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUntagResource) onAwsHawksNestServiceFacadeUntagResource();
        else otherwise(Value);
    }
}
