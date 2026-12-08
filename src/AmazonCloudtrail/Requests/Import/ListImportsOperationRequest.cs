using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Import;

/// <summary>
/// The inputs of the ListImports operation.
/// </summary>
public sealed record ListImportsOperationRequest
{
    public required XAmzTargetListImports XAmzTarget { get; init; }
}
