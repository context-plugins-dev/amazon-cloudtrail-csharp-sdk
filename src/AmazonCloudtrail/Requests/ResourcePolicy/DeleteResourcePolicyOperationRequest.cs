using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyOperationRequest
{
    public required XAmzTargetAwsCloudTrailResourcePolicyApi XAmzTarget { get; init; }
}
