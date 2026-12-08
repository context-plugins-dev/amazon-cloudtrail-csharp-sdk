using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the StopEventDataStoreIngestion operation.
/// </summary>
public sealed record StopEventDataStoreIngestionOperationRequest
{
    public required XAmzTargetStopEventDataStoreIngestion XAmzTarget { get; init; }
}
