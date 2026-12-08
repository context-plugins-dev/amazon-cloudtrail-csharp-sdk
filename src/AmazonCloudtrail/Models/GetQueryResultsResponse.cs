using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record GetQueryResultsResponse
{
    /// <summary>
    /// The status of the query. Values include QUEUED, RUNNING, FINISHED, FAILED, TIMED_OUT, or CANCELLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStatus")]
    public QueryStatus? QueryStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStatistics")]
    public QueryStatistics? QueryStatistics { get; init; }

    /// <summary>
    /// Contains the individual event results of the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultRows")]
    public IReadOnlyList<IReadOnlyList<string>>? QueryResultRows { get; init; }

    /// <summary>
    /// A token you can use to get the next page of query results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The error message returned if a query failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetQueryResultsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryStatus.ValueEquals(other.QueryStatus)
            && QueryStatistics.ValueEquals(other.QueryStatistics)
            && QueryResultRows.ValueEquals(other.QueryResultRows)
            && NextToken.ValueEquals(other.NextToken)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryStatus);
        hash.AddValue(QueryStatistics);
        hash.AddValue(QueryResultRows);
        hash.AddValue(NextToken);
        hash.AddValue(ErrorMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
