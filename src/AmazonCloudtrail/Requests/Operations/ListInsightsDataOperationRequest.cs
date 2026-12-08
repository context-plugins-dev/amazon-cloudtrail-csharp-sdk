using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the ListInsightsData operation.
/// </summary>
public sealed record ListInsightsDataOperationRequest
{
    public required XAmzTargetListInsightsData XAmzTarget { get; init; }
}
