using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the GetTrailStatus operation.
/// </summary>
public sealed record GetTrailStatusOperationRequest
{
    public required XAmzTargetGetTrailStatus XAmzTarget { get; init; }
}
