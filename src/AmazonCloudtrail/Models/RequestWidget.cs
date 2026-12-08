using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record RequestWidget
{
    /// <summary>
    /// The query statement for the widget. For custom dashboard widgets, you can query across multiple event data stores as long as all event data stores exist in your account. When a query uses ? with eventTime, ? must be surrounded by single quotes as follows: '?'.
    /// </summary>
    [JsonPropertyName("QueryStatement")]
    public required string QueryStatement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional query parameters. The following query parameters are valid: $StartTime$, $EndTime$, and $Period$.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryParameters")]
    public IReadOnlyList<string>? QueryParameters { get; init; }

    /// <summary>
    /// The view properties for the widget. For more information about view properties, see View properties for widgets in the CloudTrail User Guide.
    /// </summary>
    [JsonPropertyName("ViewProperties")]
    public required IReadOnlyDictionary<string, string> ViewProperties
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestWidget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryStatement.ValueEquals(other.QueryStatement)
            && QueryParameters.ValueEquals(other.QueryParameters)
            && ViewProperties.ValueEquals(other.ViewProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryStatement);
        hash.AddValue(QueryParameters);
        hash.AddValue(ViewProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
