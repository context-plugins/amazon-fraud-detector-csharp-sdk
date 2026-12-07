using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteModel>))]
public sealed class XAmzTargetDeleteModel : OpenStringEnum<XAmzTargetDeleteModel>
{
    private XAmzTargetDeleteModel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteModel AwsHawksNestServiceFacadeDeleteModel = new(
        "AWSHawksNestServiceFacade.DeleteModel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeDeleteModel => onAwsHawksNestServiceFacadeDeleteModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteModel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteModel) onAwsHawksNestServiceFacadeDeleteModel();
        else otherwise(Value);
    }
}
