using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the DeregisterOrganizationDelegatedAdmin operation.
/// </summary>
public sealed record DeregisterOrganizationDelegatedAdminOperationRequest
{
    public required XAmzTargetDeregisterOrganizationDelegatedAdmin XAmzTarget { get; init; }
}
