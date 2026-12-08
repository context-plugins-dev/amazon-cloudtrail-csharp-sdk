using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Dashboard;

/// <summary>
/// The inputs of the UpdateDashboard operation.
/// </summary>
public sealed record UpdateDashboardOperationRequest
{
    public required XAmzTargetUpdateDashboard XAmzTarget { get; init; }
}
