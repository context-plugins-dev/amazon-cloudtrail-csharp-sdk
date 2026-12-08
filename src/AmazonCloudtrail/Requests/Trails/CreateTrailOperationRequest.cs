using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Trails;

/// <summary>
/// The inputs of the CreateTrail operation.
/// </summary>
public sealed record CreateTrailOperationRequest
{
    public required XAmzTargetAwsCloudTrailTrailsApi XAmzTarget { get; init; }
}
