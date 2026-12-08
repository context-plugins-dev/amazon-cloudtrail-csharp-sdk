using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the PutInsightSelectors operation.
/// </summary>
public sealed record PutInsightSelectorsOperationRequest
{
    public required XAmzTargetPutInsightSelectors XAmzTarget { get; init; }
}
