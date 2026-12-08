using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Dashboard;

/// <summary>
/// The inputs of the ListDashboards operation.
/// </summary>
public sealed record ListDashboardsOperationRequest
{
    public required XAmzTargetListDashboards XAmzTarget { get; init; }
}
