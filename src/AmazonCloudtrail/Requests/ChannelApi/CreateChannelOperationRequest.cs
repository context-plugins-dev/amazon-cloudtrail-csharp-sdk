using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ChannelApi;

/// <summary>
/// The inputs of the CreateChannel operation.
/// </summary>
public sealed record CreateChannelOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
