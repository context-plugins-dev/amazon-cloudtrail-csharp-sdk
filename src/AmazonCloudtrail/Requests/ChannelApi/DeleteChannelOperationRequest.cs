using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ChannelApi;

/// <summary>
/// The inputs of the DeleteChannel operation.
/// </summary>
public sealed record DeleteChannelOperationRequest
{
    public required XAmzTargetDeleteChannel XAmzTarget { get; init; }
}
