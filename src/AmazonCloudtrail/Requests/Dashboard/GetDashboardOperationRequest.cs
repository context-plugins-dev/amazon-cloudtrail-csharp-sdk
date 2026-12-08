using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Dashboard;

/// <summary>
/// The inputs of the GetDashboard operation.
/// </summary>
public sealed record GetDashboardOperationRequest
{
    public required XAmzTargetGetDashboard XAmzTarget { get; init; }
}
