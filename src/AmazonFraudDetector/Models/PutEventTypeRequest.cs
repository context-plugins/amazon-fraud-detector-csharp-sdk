using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record PutEventTypeRequest
{
    /// <summary>
    /// The name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the event type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The event type variables.
    /// </summary>
    [JsonPropertyName("eventVariables")]
    public required IReadOnlyList<string> EventVariables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event type labels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyList<string>? Labels { get; init; }

    /// <summary>
    /// The entity type for the event type. Example entity types: customer, merchant, account.
    /// </summary>
    [JsonPropertyName("entityTypes")]
    public required IReadOnlyList<string> EntityTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies if ingestion is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventIngestion")]
    public EventIngestionPutEventTypeRequest? EventIngestion { get; init; }

    /// <summary>
    /// A collection of key and value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventOrchestration")]
    public EventOrchestration? EventOrchestration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutEventTypeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EventVariables.ValueEquals(other.EventVariables)
            && Labels.ValueEquals(other.Labels)
            && EntityTypes.ValueEquals(other.EntityTypes)
            && EventIngestion.ValueEquals(other.EventIngestion)
            && Tags.ValueEquals(other.Tags)
            && EventOrchestration.ValueEquals(other.EventOrchestration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EventVariables);
        hash.AddValue(Labels);
        hash.AddValue(EntityTypes);
        hash.AddValue(EventIngestion);
        hash.AddValue(Tags);
        hash.AddValue(EventOrchestration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
