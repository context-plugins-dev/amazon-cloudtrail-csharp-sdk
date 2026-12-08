using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the GetInsightSelectors operation.
/// </summary>
public sealed record GetInsightSelectorsOperationRequest
{
    public required XAmzTargetGetInsightSelectors XAmzTarget { get; init; }
}
