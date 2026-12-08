using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.EventDataStores;

/// <summary>
/// The inputs of the DeleteEventDataStore operation.
/// </summary>
public sealed record DeleteEventDataStoreOperationRequest
{
    public required XAmzTargetDeleteEventDataStore XAmzTarget { get; init; }
}
