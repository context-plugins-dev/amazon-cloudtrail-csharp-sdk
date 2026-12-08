using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Trails;

/// <summary>
/// The inputs of the ListTrails operation.
/// </summary>
public sealed record ListTrailsOperationRequest
{
    public required XAmzTargetListTrails XAmzTarget { get; init; }
}
