using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the StartDashboardRefresh operation.
/// </summary>
public sealed record StartDashboardRefreshOperationRequest
{
    public required XAmzTargetStartDashboardRefresh XAmzTarget { get; init; }
}
