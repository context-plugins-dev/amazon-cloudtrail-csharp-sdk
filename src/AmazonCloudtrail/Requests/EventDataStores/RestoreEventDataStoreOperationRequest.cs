using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.EventDataStores;

/// <summary>
/// The inputs of the RestoreEventDataStore operation.
/// </summary>
public sealed record RestoreEventDataStoreOperationRequest
{
    public required XAmzTargetRestoreEventDataStore XAmzTarget { get; init; }
}
