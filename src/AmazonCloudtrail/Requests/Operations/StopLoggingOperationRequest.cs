using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the StopLogging operation.
/// </summary>
public sealed record StopLoggingOperationRequest
{
    public required XAmzTargetStopLogging XAmzTarget { get; init; }
}
