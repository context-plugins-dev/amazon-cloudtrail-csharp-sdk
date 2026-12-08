using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record DisableFederationRequest
{
    /// <summary>
    /// The ARN (or ID suffix of the ARN) of the event data store for which you want to disable Lake query federation.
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
