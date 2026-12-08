using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Events;

/// <summary>
/// The inputs of the LookupEvents operation.
/// </summary>
public sealed record LookupEventsOperationRequest
{
    public required XAmzTargetAwsCloudTrailEventsApi XAmzTarget { get; init; }
}
