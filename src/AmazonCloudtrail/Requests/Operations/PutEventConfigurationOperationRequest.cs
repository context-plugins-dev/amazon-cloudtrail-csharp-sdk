using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the PutEventConfiguration operation.
/// </summary>
public sealed record PutEventConfigurationOperationRequest
{
    public required XAmzTargetPutEventConfiguration XAmzTarget { get; init; }
}
