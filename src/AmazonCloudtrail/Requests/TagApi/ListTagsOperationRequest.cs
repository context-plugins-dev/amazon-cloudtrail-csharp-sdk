using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.TagApi;

/// <summary>
/// The inputs of the ListTags operation.
/// </summary>
public sealed record ListTagsOperationRequest
{
    public required XAmzTargetListTags XAmzTarget { get; init; }
}
