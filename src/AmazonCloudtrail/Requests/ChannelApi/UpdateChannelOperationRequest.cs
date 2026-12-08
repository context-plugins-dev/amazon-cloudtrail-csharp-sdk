using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ChannelApi;

/// <summary>
/// The inputs of the UpdateChannel operation.
/// </summary>
public sealed record UpdateChannelOperationRequest
{
    public required XAmzTargetUpdateChannel XAmzTarget { get; init; }
}
