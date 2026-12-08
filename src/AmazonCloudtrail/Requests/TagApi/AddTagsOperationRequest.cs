using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.TagApi;

/// <summary>
/// The inputs of the AddTags operation.
/// </summary>
public sealed record AddTagsOperationRequest
{
    public required XAmzTargetAwsCloudTrailTagApi XAmzTarget { get; init; }
}
