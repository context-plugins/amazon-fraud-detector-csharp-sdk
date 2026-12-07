using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorModelsApi>))]
public sealed class XAmzTargetAmazonFraudDetectorModelsApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorModelsApi>
{
    private XAmzTargetAmazonFraudDetectorModelsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorModelsApi AwsHawksNestServiceFacadeCreateModel = new(
        "AWSHawksNestServiceFacade.CreateModel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeCreateModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadeCreateModel => onAwsHawksNestServiceFacadeCreateModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeCreateModel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeCreateModel) onAwsHawksNestServiceFacadeCreateModel();
        else otherwise(Value);
    }
}
