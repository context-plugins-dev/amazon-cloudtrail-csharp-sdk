using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record GetEventConfigurationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the trail for which the event configuration settings are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrailARN")]
    public string? TrailArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) or ID suffix of the ARN of the event data store for which the event configuration settings are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreArn")]
    public string? EventDataStoreArn { get; init; }

    /// <summary>
    /// The maximum allowed size for events stored in the specified event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEventSize")]
    public MaxEventSize? MaxEventSize { get; init; }

    /// <summary>
    /// The list of context key selectors that are configured for the event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContextKeySelectors")]
    public IReadOnlyList<ContextKeySelector>? ContextKeySelectors { get; init; }

    /// <summary>
    /// The list of aggregation configurations that are configured for the trail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregationConfigurations")]
    public IReadOnlyList<AggregationConfiguration>? AggregationConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEventConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrailArn.ValueEquals(other.TrailArn)
            && EventDataStoreArn.ValueEquals(other.EventDataStoreArn)
            && MaxEventSize.ValueEquals(other.MaxEventSize)
            && ContextKeySelectors.ValueEquals(other.ContextKeySelectors)
            && AggregationConfigurations.ValueEquals(other.AggregationConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrailArn);
        hash.AddValue(EventDataStoreArn);
        hash.AddValue(MaxEventSize);
        hash.AddValue(ContextKeySelectors);
        hash.AddValue(AggregationConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
