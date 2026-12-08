using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record Widget
{
    /// <summary>
    /// The query alias used to identify the query for the widget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryAlias")]
    public string? QueryAlias { get; init; }

    /// <summary>
    /// The SQL query statement for the widget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStatement")]
    public string? QueryStatement { get; init; }

    /// <summary>
    /// The query parameters for the widget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryParameters")]
    public IReadOnlyList<string>? QueryParameters { get; init; }

    /// <summary>
    /// The view properties for the widget. For more information about view properties, see View properties for widgets in the CloudTrail User Guide..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViewProperties")]
    public IReadOnlyDictionary<string, string>? ViewProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Widget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryAlias.ValueEquals(other.QueryAlias)
            && QueryStatement.ValueEquals(other.QueryStatement)
            && QueryParameters.ValueEquals(other.QueryParameters)
            && ViewProperties.ValueEquals(other.ViewProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryAlias);
        hash.AddValue(QueryStatement);
        hash.AddValue(QueryParameters);
        hash.AddValue(ViewProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
