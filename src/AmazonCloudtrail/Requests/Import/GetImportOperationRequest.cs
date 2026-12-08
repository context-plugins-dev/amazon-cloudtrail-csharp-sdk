using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Import;

/// <summary>
/// The inputs of the GetImport operation.
/// </summary>
public sealed record GetImportOperationRequest
{
    public required XAmzTargetAwsCloudTrailImportApi XAmzTarget { get; init; }
}
