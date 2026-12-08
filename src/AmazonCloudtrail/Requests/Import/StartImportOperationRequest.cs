using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Import;

/// <summary>
/// The inputs of the StartImport operation.
/// </summary>
public sealed record StartImportOperationRequest
{
    public required XAmzTargetStartImport XAmzTarget { get; init; }
}
