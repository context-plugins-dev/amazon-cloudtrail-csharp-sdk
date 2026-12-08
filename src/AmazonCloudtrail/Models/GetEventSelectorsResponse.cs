using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record GetEventSelectorsResponse
{
    /// <summary>
    /// The specified trail ARN that has the event selectors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrailARN")]
    public string? TrailArn { get; init; }

    /// <summary>
    /// The event selectors that are configured for the trail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSelectors")]
    public IReadOnlyList<EventSelector>? EventSelectors { get; init; }

    /// <summary>
    /// The advanced event selectors that are configured for the trail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedEventSelectors")]
    public IReadOnlyList<AdvancedEventSelector>? AdvancedEventSelectors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEventSelectorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrailArn.ValueEquals(other.TrailArn)
            && EventSelectors.ValueEquals(other.EventSelectors)
            && AdvancedEventSelectors.ValueEquals(other.AdvancedEventSelectors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrailArn);
        hash.AddValue(EventSelectors);
        hash.AddValue(AdvancedEventSelectors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
