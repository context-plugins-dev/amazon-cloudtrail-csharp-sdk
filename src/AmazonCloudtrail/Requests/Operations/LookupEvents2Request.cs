using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the LookupEvents2 operation.
/// </summary>
public sealed record LookupEvents2Request
{
    public required XAmzTargetAwsCloudTrailEventsApi XAmzTarget { get; init; }
}
