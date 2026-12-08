using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record GetChannelRequest
{
    /// <summary>
    /// The ARN or UUID of a channel.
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
