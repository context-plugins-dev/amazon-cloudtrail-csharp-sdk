using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record LookupAttribute
{
    /// <summary>
    /// Specifies an attribute on which to filter the events returned.
    /// </summary>
    [JsonPropertyName("AttributeKey")]
    public required AttributeKey AttributeKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a value for the specified AttributeKey. The maximum length for the AttributeValue is 2000 characters. The following characters ('_', ' ', ',', '\\n') count as two characters towards the 2000 character limit.
    /// </summary>
    [JsonPropertyName("AttributeValue")]
    public required string AttributeValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
