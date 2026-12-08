using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Trails;

/// <summary>
/// The inputs of the DescribeTrails operation.
/// </summary>
public sealed record DescribeTrailsOperationRequest
{
    public required XAmzTargetDescribeTrails XAmzTarget { get; init; }
}
