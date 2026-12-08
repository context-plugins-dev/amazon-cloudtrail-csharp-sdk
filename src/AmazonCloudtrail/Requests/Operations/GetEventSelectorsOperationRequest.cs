using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the GetEventSelectors operation.
/// </summary>
public sealed record GetEventSelectorsOperationRequest
{
    public required XAmzTargetGetEventSelectors XAmzTarget { get; init; }
}
