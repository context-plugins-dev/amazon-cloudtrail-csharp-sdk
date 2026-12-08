using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record DescribeQueryRequest
{
    /// <summary>
    /// The ARN (or the ID suffix of the ARN) of an event data store on which the specified query was run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStore")]
    public string? EventDataStore { get; init; }

    /// <summary>
    /// The query ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The alias that identifies a query template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryAlias")]
    public string? QueryAlias { get; init; }

    /// <summary>
    /// The ID of the dashboard refresh.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshId")]
    public string? RefreshId { get; init; }

    /// <summary>
    /// The account ID of the event data store owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreOwnerAccountId")]
    public string? EventDataStoreOwnerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
