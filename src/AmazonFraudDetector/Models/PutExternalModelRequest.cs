using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record PutExternalModelRequest
{
    /// <summary>
    /// The model endpoints name.
    /// </summary>
    [JsonPropertyName("modelEndpoint")]
    public required string ModelEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source of the model.
    /// </summary>
    [JsonPropertyName("modelSource")]
    public string ModelSource { get; } = "SAGEMAKER";

    /// <summary>
    /// The IAM role used to invoke the model endpoint.
    /// </summary>
    [JsonPropertyName("invokeModelEndpointRoleArn")]
    public required string InvokeModelEndpointRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("inputConfiguration")]
    public required ModelInputConfiguration InputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputConfiguration")]
    public required ModelOutputConfiguration OutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model endpoint’s status in Amazon Fraud Detector.
    /// </summary>
    [JsonPropertyName("modelEndpointStatus")]
    public required ModelEndpointStatusPutExternalModelRequest ModelEndpointStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A collection of key and value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutExternalModelRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelEndpoint.ValueEquals(other.ModelEndpoint)
            && ModelSource.ValueEquals(other.ModelSource)
            && InvokeModelEndpointRoleArn.ValueEquals(other.InvokeModelEndpointRoleArn)
            && InputConfiguration.ValueEquals(other.InputConfiguration)
            && OutputConfiguration.ValueEquals(other.OutputConfiguration)
            && ModelEndpointStatus.ValueEquals(other.ModelEndpointStatus)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelEndpoint);
        hash.AddValue(ModelSource);
        hash.AddValue(InvokeModelEndpointRoleArn);
        hash.AddValue(InputConfiguration);
        hash.AddValue(OutputConfiguration);
        hash.AddValue(ModelEndpointStatus);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
