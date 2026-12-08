using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Trails;

/// <summary>
/// The inputs of the UpdateTrail operation.
/// </summary>
public sealed record UpdateTrailOperationRequest
{
    public required XAmzTargetUpdateTrail XAmzTarget { get; init; }
}
