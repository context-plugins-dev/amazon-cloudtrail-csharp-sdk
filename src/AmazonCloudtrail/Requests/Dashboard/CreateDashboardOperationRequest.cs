using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Dashboard;

/// <summary>
/// The inputs of the CreateDashboard operation.
/// </summary>
public sealed record CreateDashboardOperationRequest
{
    public required XAmzTargetAwsCloudTrailDashboardApi XAmzTarget { get; init; }
}
