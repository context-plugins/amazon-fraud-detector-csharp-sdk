using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorTagsApi>))]
public sealed class XAmzTargetAmazonFraudDetectorTagsApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorTagsApi>
{
    private XAmzTargetAmazonFraudDetectorTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorTagsApi AwsHawksNestServiceFacadeListTagsForResource = new(
        "AWSHawksNestServiceFacade.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeListTagsForResource => onAwsHawksNestServiceFacadeListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeListTagsForResource, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeListTagsForResource) onAwsHawksNestServiceFacadeListTagsForResource();
        else otherwise(Value);
    }
}
