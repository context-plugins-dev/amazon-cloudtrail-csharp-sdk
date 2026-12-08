using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.QueryApi;

/// <summary>
/// The inputs of the ListQueries operation.
/// </summary>
public sealed record ListQueriesOperationRequest
{
    public required XAmzTargetListQueries XAmzTarget { get; init; }
}
