using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateModel>))]
public sealed class XAmzTargetUpdateModel : OpenStringEnum<XAmzTargetUpdateModel>
{
    private XAmzTargetUpdateModel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateModel AwsHawksNestServiceFacadeUpdateModel = new(
        "AWSHawksNestServiceFacade.UpdateModel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeUpdateModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeUpdateModel => onAwsHawksNestServiceFacadeUpdateModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeUpdateModel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeUpdateModel) onAwsHawksNestServiceFacadeUpdateModel();
        else otherwise(Value);
    }
}
