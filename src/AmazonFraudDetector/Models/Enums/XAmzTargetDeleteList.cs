using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteList>))]
public sealed class XAmzTargetDeleteList : OpenStringEnum<XAmzTargetDeleteList>
{
    private XAmzTargetDeleteList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteList AwsHawksNestServiceFacadeDeleteList = new(
        "AWSHawksNestServiceFacade.DeleteList");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteList => onAwsHawksNestServiceFacadeDeleteList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteList, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteList) onAwsHawksNestServiceFacadeDeleteList();
        else otherwise(Value);
    }
}
