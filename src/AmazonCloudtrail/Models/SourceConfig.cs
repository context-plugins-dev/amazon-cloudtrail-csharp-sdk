using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record SourceConfig
{
    /// <summary>
    /// Specifies whether the channel applies to a single Region or to all Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyToAllRegions")]
    public bool? ApplyToAllRegions { get; init; }

    /// <summary>
    /// The advanced event selectors that are configured for the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedEventSelectors")]
    public IReadOnlyList<AdvancedEventSelector>? AdvancedEventSelectors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplyToAllRegions.ValueEquals(other.ApplyToAllRegions)
            && AdvancedEventSelectors.ValueEquals(other.AdvancedEventSelectors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplyToAllRegions);
        hash.AddValue(AdvancedEventSelectors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
