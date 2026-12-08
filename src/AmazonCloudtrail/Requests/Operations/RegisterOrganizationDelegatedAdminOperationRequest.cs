using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the RegisterOrganizationDelegatedAdmin operation.
/// </summary>
public sealed record RegisterOrganizationDelegatedAdminOperationRequest
{
    public required XAmzTargetRegisterOrganizationDelegatedAdmin XAmzTarget { get; init; }
}
