using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.QueryApi;

/// <summary>
/// The inputs of the GenerateQuery operation.
/// </summary>
public sealed record GenerateQueryOperationRequest
{
    public required XAmzTargetGenerateQuery XAmzTarget { get; init; }
}
