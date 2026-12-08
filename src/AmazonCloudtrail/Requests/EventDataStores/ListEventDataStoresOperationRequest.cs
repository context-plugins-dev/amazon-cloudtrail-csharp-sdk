using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.EventDataStores;

/// <summary>
/// The inputs of the ListEventDataStores operation.
/// </summary>
public sealed record ListEventDataStoresOperationRequest
{
    public required XAmzTargetListEventDataStores XAmzTarget { get; init; }
}
