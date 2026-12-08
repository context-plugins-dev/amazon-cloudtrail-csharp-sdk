using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.QueryApi;

/// <summary>
/// The inputs of the StartQuery operation.
/// </summary>
public sealed record StartQueryOperationRequest
{
    public required XAmzTargetStartQuery XAmzTarget { get; init; }
}
