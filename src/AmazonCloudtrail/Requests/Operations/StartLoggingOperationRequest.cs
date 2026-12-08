using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the StartLogging operation.
/// </summary>
public sealed record StartLoggingOperationRequest
{
    public required XAmzTargetStartLogging XAmzTarget { get; init; }
}
