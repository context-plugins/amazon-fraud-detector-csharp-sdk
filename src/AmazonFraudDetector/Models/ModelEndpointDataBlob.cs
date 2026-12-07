using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record ModelEndpointDataBlob
{
    /// <summary>
    /// The byte buffer of the Amazon SageMaker model endpoint input data blob.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("byteBuffer")]
    public string? ByteBuffer { get; init; }

    /// <summary>
    /// The content type of the Amazon SageMaker model endpoint input data blob.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
