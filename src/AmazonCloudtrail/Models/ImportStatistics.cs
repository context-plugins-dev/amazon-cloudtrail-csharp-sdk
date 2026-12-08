using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record ImportStatistics
{
    /// <summary>
    /// The number of S3 prefixes found for the import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixesFound")]
    public int? PrefixesFound { get; init; }

    /// <summary>
    /// The number of S3 prefixes that completed import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixesCompleted")]
    public int? PrefixesCompleted { get; init; }

    /// <summary>
    /// The number of log files that completed import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesCompleted")]
    public int? FilesCompleted { get; init; }

    /// <summary>
    /// The number of trail events imported into the event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventsCompleted")]
    public int? EventsCompleted { get; init; }

    /// <summary>
    /// The number of failed entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedEntries")]
    public int? FailedEntries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
