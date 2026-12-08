using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record StopImportRequest
{
    /// <summary>
    /// The ID of the import.
    /// </summary>
    [JsonPropertyName("ImportId")]
    public required string ImportId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
