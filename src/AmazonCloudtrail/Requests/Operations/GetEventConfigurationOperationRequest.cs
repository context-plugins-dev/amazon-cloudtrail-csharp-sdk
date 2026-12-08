using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the GetEventConfiguration operation.
/// </summary>
public sealed record GetEventConfigurationOperationRequest
{
    public required XAmzTargetGetEventConfiguration XAmzTarget { get; init; }
}
