using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Dashboard;

/// <summary>
/// The inputs of the DeleteDashboard operation.
/// </summary>
public sealed record DeleteDashboardOperationRequest
{
    public required XAmzTargetDeleteDashboard XAmzTarget { get; init; }
}
