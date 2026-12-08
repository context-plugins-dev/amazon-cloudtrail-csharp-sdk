using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.EventDataStores;

/// <summary>
/// The inputs of the UpdateEventDataStore operation.
/// </summary>
public sealed record UpdateEventDataStoreOperationRequest
{
    public required XAmzTargetUpdateEventDataStore XAmzTarget { get; init; }
}
