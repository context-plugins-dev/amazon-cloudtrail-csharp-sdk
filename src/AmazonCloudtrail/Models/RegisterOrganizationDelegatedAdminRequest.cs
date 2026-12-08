using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record RegisterOrganizationDelegatedAdminRequest
{
    /// <summary>
    /// An organization member account ID that you want to designate as a delegated administrator.
    /// </summary>
    [JsonPropertyName("MemberAccountId")]
    public required string MemberAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
