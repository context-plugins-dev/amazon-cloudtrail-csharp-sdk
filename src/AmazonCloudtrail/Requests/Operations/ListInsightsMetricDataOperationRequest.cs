using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the ListInsightsMetricData operation.
/// </summary>
public sealed record ListInsightsMetricDataOperationRequest
{
    public required XAmzTargetListInsightsMetricData XAmzTarget { get; init; }
}
