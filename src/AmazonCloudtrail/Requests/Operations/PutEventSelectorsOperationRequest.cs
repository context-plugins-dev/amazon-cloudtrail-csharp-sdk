using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the PutEventSelectors operation.
/// </summary>
public sealed record PutEventSelectorsOperationRequest
{
    public required XAmzTargetPutEventSelectors XAmzTarget { get; init; }
}
