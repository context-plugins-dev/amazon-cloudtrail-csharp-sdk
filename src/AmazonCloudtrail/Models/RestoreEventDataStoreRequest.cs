using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record RestoreEventDataStoreRequest
{
    /// <summary>
    /// The ARN (or the ID suffix of the ARN) of the event data store that you want to restore.
    /// </summary>
    [JsonPropertyName("EventDataStore")]
    public required string EventDataStore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
