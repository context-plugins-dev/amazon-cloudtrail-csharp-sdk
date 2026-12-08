using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.ChannelApi;

/// <summary>
/// The inputs of the GetChannel operation.
/// </summary>
public sealed record GetChannelOperationRequest
{
    public required XAmzTargetGetChannel XAmzTarget { get; init; }
}
