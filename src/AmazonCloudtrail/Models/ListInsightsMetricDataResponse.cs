using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record ListInsightsMetricDataResponse
{
    /// <summary>
    /// Specifies the ARN of the trail. This is only returned when Insights is enabled on a trail logging data events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrailARN")]
    public string? TrailArn { get; init; }

    /// <summary>
    /// The Amazon Web Services service to which the request was made, such as iam.amazonaws.com or s3.amazonaws.com.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSource")]
    public string? EventSource { get; init; }

    /// <summary>
    /// The name of the event, typically the Amazon Web Services API on which unusual levels of activity were recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventName")]
    public string? EventName { get; init; }

    /// <summary>
    /// The type of CloudTrail Insights event, which is either ApiCallRateInsight or ApiErrorRateInsight. The ApiCallRateInsight Insights type analyzes write-only management API calls that are aggregated per minute against a baseline API call volume. The ApiErrorRateInsight Insights type analyzes management API calls that result in error codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsightType")]
    public InsightTypeVariantYaqqdq? InsightType { get; init; }

    /// <summary>
    /// Only returned if InsightType parameter was set to ApiErrorRateInsight. If returning metrics for the ApiErrorRateInsight Insights type, this is the error to retrieve data for. For example, AccessDenied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// List of timestamps at intervals corresponding to the specified time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamps")]
    public IReadOnlyList<DateTimeOffset>? Timestamps { get; init; }

    /// <summary>
    /// List of values representing the API call rate or error rate at each timestamp. The number of values is equal to the number of timestamps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Values")]
    public IReadOnlyList<double>? Values { get; init; }

    /// <summary>
    /// Only returned if the full results could not be returned in a single query. You can set the NextToken parameter in the next request to this value to continue retrieval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListInsightsMetricDataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrailArn.ValueEquals(other.TrailArn)
            && EventSource.ValueEquals(other.EventSource)
            && EventName.ValueEquals(other.EventName)
            && InsightType.ValueEquals(other.InsightType)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && Timestamps.ValueEquals(other.Timestamps)
            && Values.ValueEquals(other.Values)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrailArn);
        hash.AddValue(EventSource);
        hash.AddValue(EventName);
        hash.AddValue(InsightType);
        hash.AddValue(ErrorCode);
        hash.AddValue(Timestamps);
        hash.AddValue(Values);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
