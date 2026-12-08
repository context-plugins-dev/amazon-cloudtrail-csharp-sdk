using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record EnableFederationResponse
{
    /// <summary>
    /// The ARN of the event data store for which you enabled Lake query federation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreArn")]
    public string? EventDataStoreArn { get; init; }

    /// <summary>
    /// The federation status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederationStatus")]
    public FederationStatusAwsCloudTrailOperationsApi? FederationStatus { get; init; }

    /// <summary>
    /// The ARN of the federation role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederationRoleArn")]
    public string? FederationRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
