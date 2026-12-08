using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.QueryApi;

/// <summary>
/// The inputs of the CancelQuery operation.
/// </summary>
public sealed record CancelQueryOperationRequest
{
    public required XAmzTargetAwsCloudTrailQueryApi XAmzTarget { get; init; }
}
