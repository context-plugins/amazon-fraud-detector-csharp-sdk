using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetListElements>))]
public sealed class XAmzTargetGetListElements : OpenStringEnum<XAmzTargetGetListElements>
{
    private XAmzTargetGetListElements(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetListElements AwsHawksNestServiceFacadeGetListElements = new(
        "AWSHawksNestServiceFacade.GetListElements");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeGetListElements,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeGetListElements => onAwsHawksNestServiceFacadeGetListElements(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeGetListElements, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeGetListElements) onAwsHawksNestServiceFacadeGetListElements();
        else otherwise(Value);
    }
}
