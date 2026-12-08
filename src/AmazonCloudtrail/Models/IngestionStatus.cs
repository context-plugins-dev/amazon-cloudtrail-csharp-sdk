using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record IngestionStatus
{
    /// <summary>
    /// The time stamp of the most recent successful ingestion of events for the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestIngestionSuccessTime")]
    public DateTimeOffset? LatestIngestionSuccessTime { get; init; }

    /// <summary>
    /// The event ID of the most recent successful ingestion of events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestIngestionSuccessEventID")]
    public string? LatestIngestionSuccessEventId { get; init; }

    /// <summary>
    /// The error code for the most recent failure to ingest events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestIngestionErrorCode")]
    public string? LatestIngestionErrorCode { get; init; }

    /// <summary>
    /// The time stamp of the most recent attempt to ingest events on the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestIngestionAttemptTime")]
    public DateTimeOffset? LatestIngestionAttemptTime { get; init; }

    /// <summary>
    /// The event ID of the most recent attempt to ingest events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestIngestionAttemptEventID")]
    public string? LatestIngestionAttemptEventId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
