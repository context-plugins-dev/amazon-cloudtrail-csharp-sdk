using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Trails;

/// <summary>
/// The inputs of the DeleteTrail operation.
/// </summary>
public sealed record DeleteTrailOperationRequest
{
    public required XAmzTargetDeleteTrail XAmzTarget { get; init; }
}
