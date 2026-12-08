using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.TagApi;

/// <summary>
/// The inputs of the RemoveTags operation.
/// </summary>
public sealed record RemoveTagsOperationRequest
{
    public required XAmzTargetRemoveTags XAmzTarget { get; init; }
}
