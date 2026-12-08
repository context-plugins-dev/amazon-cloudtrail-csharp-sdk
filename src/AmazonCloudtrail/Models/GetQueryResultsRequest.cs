using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record GetQueryResultsRequest
{
    /// <summary>
    /// The ARN (or ID suffix of the ARN) of the event data store against which the query was run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStore")]
    public string? EventDataStore { get; init; }

    /// <summary>
    /// The ID of the query for which you want to get results.
    /// </summary>
    [JsonPropertyName("QueryId")]
    public required string QueryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A token you can use to get the next page of query results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of query results to display on a single page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxQueryResults")]
    public int? MaxQueryResults { get; init; }

    /// <summary>
    /// The account ID of the event data store owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreOwnerAccountId")]
    public string? EventDataStoreOwnerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
