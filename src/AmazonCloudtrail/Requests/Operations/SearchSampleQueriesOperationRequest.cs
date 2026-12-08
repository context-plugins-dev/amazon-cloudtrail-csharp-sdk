using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the SearchSampleQueries operation.
/// </summary>
public sealed record SearchSampleQueriesOperationRequest
{
    public required XAmzTargetSearchSampleQueries XAmzTarget { get; init; }
}
