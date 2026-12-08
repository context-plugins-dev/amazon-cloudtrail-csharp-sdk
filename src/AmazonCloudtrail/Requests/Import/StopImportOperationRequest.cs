using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Import;

/// <summary>
/// The inputs of the StopImport operation.
/// </summary>
public sealed record StopImportOperationRequest
{
    public required XAmzTargetStopImport XAmzTarget { get; init; }
}
