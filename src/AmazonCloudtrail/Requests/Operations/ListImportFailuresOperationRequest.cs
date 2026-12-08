using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the ListImportFailures operation.
/// </summary>
public sealed record ListImportFailuresOperationRequest
{
    public required XAmzTargetListImportFailures XAmzTarget { get; init; }
}
