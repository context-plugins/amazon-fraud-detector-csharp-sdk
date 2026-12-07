using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateList>))]
public sealed class XAmzTargetUpdateList : OpenStringEnum<XAmzTargetUpdateList>
{
    private XAmzTargetUpdateList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateList AwsHawksNestServiceFacadeUpdateList = new(
        "AWSHawksNestServiceFacade.UpdateList");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeUpdateList => onAwsHawksNestServiceFacadeUpdateList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateList, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateList) onAwsHawksNestServiceFacadeUpdateList();
        else otherwise(Value);
    }
}
