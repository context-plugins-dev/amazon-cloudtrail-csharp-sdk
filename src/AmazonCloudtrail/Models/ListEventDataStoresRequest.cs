using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record ListEventDataStoresRequest
{
    /// <summary>
    /// A token you can use to get the next page of event data store results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of event data stores to display on a single page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
