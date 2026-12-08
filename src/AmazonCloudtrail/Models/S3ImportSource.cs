using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record S3ImportSource
{
    /// <summary>
    /// The URI for the source S3 bucket.
    /// </summary>
    [JsonPropertyName("S3LocationUri")]
    public required string S3LocationUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Region associated with the source S3 bucket.
    /// </summary>
    [JsonPropertyName("S3BucketRegion")]
    public required string S3BucketRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM ARN role used to access the source S3 bucket.
    /// </summary>
    [JsonPropertyName("S3BucketAccessRoleArn")]
    public required string S3BucketAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
