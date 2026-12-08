using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the DisableFederation operation.
/// </summary>
public sealed record DisableFederationOperationRequest
{
    public required XAmzTargetDisableFederation XAmzTarget { get; init; }
}
