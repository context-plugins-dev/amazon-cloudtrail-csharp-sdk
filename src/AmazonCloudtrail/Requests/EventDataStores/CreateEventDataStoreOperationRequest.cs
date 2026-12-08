using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.EventDataStores;

/// <summary>
/// The inputs of the CreateEventDataStore operation.
/// </summary>
public sealed record CreateEventDataStoreOperationRequest
{
    public required XAmzTargetAwsCloudTrailEventDataStoresApi XAmzTarget { get; init; }
}
