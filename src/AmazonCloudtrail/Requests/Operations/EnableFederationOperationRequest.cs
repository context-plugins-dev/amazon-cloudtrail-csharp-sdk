using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the EnableFederation operation.
/// </summary>
public sealed record EnableFederationOperationRequest
{
    public required XAmzTargetEnableFederation XAmzTarget { get; init; }
}
