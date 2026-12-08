using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record PutEventConfigurationRequest
{
    /// <summary>
    /// The name of the trail for which you want to update event configuration settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrailName")]
    public string? TrailName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) or ID suffix of the ARN of the event data store for which event configuration settings are updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStore")]
    public string? EventDataStore { get; init; }

    /// <summary>
    /// The maximum allowed size for events to be stored in the specified event data store. If you are using context key selectors, MaxEventSize must be set to Large.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEventSize")]
    public MaxEventSizePutEventConfigurationRequest? MaxEventSize { get; init; }

    /// <summary>
    /// A list of context key selectors that will be included to provide enriched event data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContextKeySelectors")]
    public IReadOnlyList<ContextKeySelector>? ContextKeySelectors { get; init; }

    /// <summary>
    /// The list of aggregation configurations that you want to configure for the trail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregationConfigurations")]
    public IReadOnlyList<AggregationConfiguration>? AggregationConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutEventConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrailName.ValueEquals(other.TrailName)
            && EventDataStore.ValueEquals(other.EventDataStore)
            && MaxEventSize.ValueEquals(other.MaxEventSize)
            && ContextKeySelectors.ValueEquals(other.ContextKeySelectors)
            && AggregationConfigurations.ValueEquals(other.AggregationConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrailName);
        hash.AddValue(EventDataStore);
        hash.AddValue(MaxEventSize);
        hash.AddValue(ContextKeySelectors);
        hash.AddValue(AggregationConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
