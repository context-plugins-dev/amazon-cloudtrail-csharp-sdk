using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the StartEventDataStoreIngestion operation.
/// </summary>
public sealed record StartEventDataStoreIngestionOperationRequest
{
    public required XAmzTargetStartEventDataStoreIngestion XAmzTarget { get; init; }
}
