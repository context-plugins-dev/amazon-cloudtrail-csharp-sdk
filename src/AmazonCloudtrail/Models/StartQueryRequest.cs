using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record StartQueryRequest
{
    /// <summary>
    /// The SQL code of your query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStatement")]
    public string? QueryStatement { get; init; }

    /// <summary>
    /// The URI for the S3 bucket where CloudTrail delivers the query results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryS3Uri")]
    public string? DeliveryS3Uri { get; init; }

    /// <summary>
    /// The alias that identifies a query template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryAlias")]
    public string? QueryAlias { get; init; }

    /// <summary>
    /// The query parameters for the specified QueryAlias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryParameters")]
    public IReadOnlyList<string>? QueryParameters { get; init; }

    /// <summary>
    /// The account ID of the event data store owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreOwnerAccountId")]
    public string? EventDataStoreOwnerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryStatement.ValueEquals(other.QueryStatement)
            && DeliveryS3Uri.ValueEquals(other.DeliveryS3Uri)
            && QueryAlias.ValueEquals(other.QueryAlias)
            && QueryParameters.ValueEquals(other.QueryParameters)
            && EventDataStoreOwnerAccountId.ValueEquals(other.EventDataStoreOwnerAccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryStatement);
        hash.AddValue(DeliveryS3Uri);
        hash.AddValue(QueryAlias);
        hash.AddValue(QueryParameters);
        hash.AddValue(EventDataStoreOwnerAccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
