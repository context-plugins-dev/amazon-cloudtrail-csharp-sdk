using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record PutEventSelectorsResponse
{
    /// <summary>
    /// Specifies the ARN of the trail that was updated with event selectors. The following is the format of a trail ARN. arn:aws:cloudtrail:us-east-2:123456789012:trail/MyTrail
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrailARN")]
    public string? TrailArn { get; init; }

    /// <summary>
    /// Specifies the event selectors configured for your trail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSelectors")]
    public IReadOnlyList<EventSelector>? EventSelectors { get; init; }

    /// <summary>
    /// Specifies the advanced event selectors configured for your trail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedEventSelectors")]
    public IReadOnlyList<AdvancedEventSelector>? AdvancedEventSelectors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutEventSelectorsResponse? other)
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
