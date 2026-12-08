using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Trails;

/// <summary>
/// The inputs of the GetTrail operation.
/// </summary>
public sealed record GetTrailOperationRequest
{
    public required XAmzTargetGetTrail XAmzTarget { get; init; }
}
