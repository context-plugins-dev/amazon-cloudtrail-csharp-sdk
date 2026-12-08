using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record ImportSource
{
    [JsonPropertyName("S3")]
    public required S3ImportSource S3
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
