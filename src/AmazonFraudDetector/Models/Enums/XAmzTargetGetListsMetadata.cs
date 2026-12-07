using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetListsMetadata>))]
public sealed class XAmzTargetGetListsMetadata : OpenStringEnum<XAmzTargetGetListsMetadata>
{
    private XAmzTargetGetListsMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetListsMetadata AwsHawksNestServiceFacadeGetListsMetadata = new(
        "AWSHawksNestServiceFacade.GetListsMetadata");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetListsMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetListsMetadata => onAwsHawksNestServiceFacadeGetListsMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetListsMetadata, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetListsMetadata) onAwsHawksNestServiceFacadeGetListsMetadata();
        else otherwise(Value);
    }
}
