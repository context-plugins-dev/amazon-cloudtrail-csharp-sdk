using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record DeleteChannelRequest
{
    /// <summary>
    /// The ARN or the UUID value of the channel that you want to delete.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required string Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
