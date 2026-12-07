using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record Entity
{
    /// <summary>
    /// The entity type.
    /// </summary>
    [JsonPropertyName("entityType")]
    public required string EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity ID. If you do not know the entityId, you can pass unknown, which is areserved string literal.
    /// </summary>
    [JsonPropertyName("entityId")]
    public required string EntityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
