using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record PutInsightSelectorsResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of a trail for which you want to change or add Insights selectors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrailARN")]
    public string? TrailArn { get; init; }

    /// <summary>
    /// Contains the Insights types you want to log on a specific category of events in a trail or event data store. ApiCallRateInsight and ApiErrorRateInsight are valid Insight types.The EventCategory field can specify Management or Data events or both. For event data store, you can only log Insights for management events only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsightSelectors")]
    public IReadOnlyList<InsightSelector>? InsightSelectors { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source event data store for which you want to change or add Insights selectors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreArn")]
    public string? EventDataStoreArn { get; init; }

    /// <summary>
    /// The ARN of the destination event data store that logs Insights events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsightsDestination")]
    public string? InsightsDestination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutInsightSelectorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrailArn.ValueEquals(other.TrailArn)
            && InsightSelectors.ValueEquals(other.InsightSelectors)
            && EventDataStoreArn.ValueEquals(other.EventDataStoreArn)
            && InsightsDestination.ValueEquals(other.InsightsDestination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrailArn);
        hash.AddValue(InsightSelectors);
        hash.AddValue(EventDataStoreArn);
        hash.AddValue(InsightsDestination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
