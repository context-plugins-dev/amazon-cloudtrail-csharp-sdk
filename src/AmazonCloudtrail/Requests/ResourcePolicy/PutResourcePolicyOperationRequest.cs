using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyOperationRequest
{
    public required XAmzTargetPutResourcePolicy XAmzTarget { get; init; }
}
