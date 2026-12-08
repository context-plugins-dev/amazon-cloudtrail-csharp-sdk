using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record AggregationConfiguration
{
    /// <summary>
    /// A list of aggregation templates that can be used to configure event aggregation.
    /// </summary>
    [JsonPropertyName("Templates")]
    public required IReadOnlyList<Template> Templates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the event category for which aggregation should be performed.
    /// </summary>
    [JsonPropertyName("EventCategory")]
    public string EventCategory { get; } = "Data";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AggregationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Templates.ValueEquals(other.Templates)
            && EventCategory.ValueEquals(other.EventCategory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Templates);
        hash.AddValue(EventCategory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
