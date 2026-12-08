using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.QueryApi;

/// <summary>
/// The inputs of the DescribeQuery operation.
/// </summary>
public sealed record DescribeQueryOperationRequest
{
    public required XAmzTargetDescribeQuery XAmzTarget { get; init; }
}
