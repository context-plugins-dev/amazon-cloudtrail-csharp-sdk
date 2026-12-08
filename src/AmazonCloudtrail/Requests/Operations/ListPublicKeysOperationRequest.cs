using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the ListPublicKeys operation.
/// </summary>
public sealed record ListPublicKeysOperationRequest
{
    public required XAmzTargetListPublicKeys XAmzTarget { get; init; }
}
