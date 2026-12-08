using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record PublicKey
{
    /// <summary>
    /// The DER encoded public key value in PKCS#1 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    /// <summary>
    /// The starting time of validity of the public key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidityStartTime")]
    public DateTimeOffset? ValidityStartTime { get; init; }

    /// <summary>
    /// The ending time of validity of the public key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidityEndTime")]
    public DateTimeOffset? ValidityEndTime { get; init; }

    /// <summary>
    /// The fingerprint of the public key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fingerprint")]
    public string? Fingerprint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
