using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.EventDataStores;

/// <summary>
/// The inputs of the GetEventDataStore operation.
/// </summary>
public sealed record GetEventDataStoreOperationRequest
{
    public required XAmzTargetGetEventDataStore XAmzTarget { get; init; }
}
