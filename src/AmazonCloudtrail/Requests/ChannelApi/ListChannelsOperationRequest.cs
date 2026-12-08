using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ChannelApi;

/// <summary>
/// The inputs of the ListChannels operation.
/// </summary>
public sealed record ListChannelsOperationRequest
{
    public required XAmzTargetListChannels XAmzTarget { get; init; }
}
