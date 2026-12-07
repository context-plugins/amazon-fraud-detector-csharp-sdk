using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AwsHawksNestServiceFacadeTagResource = new(
        "AWSHawksNestServiceFacade.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeTagResource => onAwsHawksNestServiceFacadeTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeTagResource, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeTagResource) onAwsHawksNestServiceFacadeTagResource();
        else otherwise(Value);
    }
}
