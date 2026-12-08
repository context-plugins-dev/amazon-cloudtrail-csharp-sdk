using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record DeregisterOrganizationDelegatedAdminRequest
{
    /// <summary>
    /// A delegated administrator account ID. This is a member account in an organization that is currently designated as a delegated administrator.
    /// </summary>
    [JsonPropertyName("DelegatedAdminAccountId")]
    public required string DelegatedAdminAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
