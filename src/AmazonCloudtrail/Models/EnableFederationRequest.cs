using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record EnableFederationRequest
{
    /// <summary>
    /// The ARN (or ID suffix of the ARN) of the event data store for which you want to enable Lake query federation.
    /// </summary>
    [JsonPropertyName("EventDataStore")]
    public required string EventDataStore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the federation role to use for the event data store. Amazon Web Services services like Lake Formation use this federation role to access data for the federated event data store. The federation role must exist in your account and provide the required minimum permissions.
    /// </summary>
    [JsonPropertyName("FederationRoleArn")]
    public required string FederationRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
