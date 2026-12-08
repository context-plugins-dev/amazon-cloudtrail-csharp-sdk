using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record GetTrailStatusResponse
{
    /// <summary>
    /// Whether the CloudTrail trail is currently logging Amazon Web Services API calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsLogging")]
    public bool? IsLogging { get; init; }

    /// <summary>
    /// Displays any Amazon S3 error that CloudTrail encountered when attempting to deliver log files to the designated bucket. For more information, see Error Responses in the Amazon S3 API Reference. This error occurs only when there is a problem with the destination S3 bucket, and does not occur for requests that time out. To resolve the issue, fix the bucket policy so that CloudTrail can write to the bucket; or create a new bucket and call UpdateTrail to specify the new bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryError")]
    public string? LatestDeliveryError { get; init; }

    /// <summary>
    /// Displays any Amazon SNS error that CloudTrail encountered when attempting to send a notification. For more information about Amazon SNS errors, see the Amazon SNS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestNotificationError")]
    public string? LatestNotificationError { get; init; }

    /// <summary>
    /// Specifies the date and time that CloudTrail last delivered log files to an account's Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryTime")]
    public DateTimeOffset? LatestDeliveryTime { get; init; }

    /// <summary>
    /// Specifies the date and time of the most recent Amazon SNS notification that CloudTrail has written a new log file to an account's Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestNotificationTime")]
    public DateTimeOffset? LatestNotificationTime { get; init; }

    /// <summary>
    /// Specifies the most recent date and time when CloudTrail started recording API calls for an Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartLoggingTime")]
    public DateTimeOffset? StartLoggingTime { get; init; }

    /// <summary>
    /// Specifies the most recent date and time when CloudTrail stopped recording API calls for an Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StopLoggingTime")]
    public DateTimeOffset? StopLoggingTime { get; init; }

    /// <summary>
    /// Displays any CloudWatch Logs error that CloudTrail encountered when attempting to deliver logs to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestCloudWatchLogsDeliveryError")]
    public string? LatestCloudWatchLogsDeliveryError { get; init; }

    /// <summary>
    /// Displays the most recent date and time when CloudTrail delivered logs to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestCloudWatchLogsDeliveryTime")]
    public DateTimeOffset? LatestCloudWatchLogsDeliveryTime { get; init; }

    /// <summary>
    /// Specifies the date and time that CloudTrail last delivered a digest file to an account's Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDigestDeliveryTime")]
    public DateTimeOffset? LatestDigestDeliveryTime { get; init; }

    /// <summary>
    /// Displays any Amazon S3 error that CloudTrail encountered when attempting to deliver a digest file to the designated bucket. For more information, see Error Responses in the Amazon S3 API Reference. This error occurs only when there is a problem with the destination S3 bucket, and does not occur for requests that time out. To resolve the issue, fix the bucket policy so that CloudTrail can write to the bucket; or create a new bucket and call UpdateTrail to specify the new bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDigestDeliveryError")]
    public string? LatestDigestDeliveryError { get; init; }

    /// <summary>
    /// This field is no longer in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryAttemptTime")]
    public string? LatestDeliveryAttemptTime { get; init; }

    /// <summary>
    /// This field is no longer in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestNotificationAttemptTime")]
    public string? LatestNotificationAttemptTime { get; init; }

    /// <summary>
    /// This field is no longer in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestNotificationAttemptSucceeded")]
    public string? LatestNotificationAttemptSucceeded { get; init; }

    /// <summary>
    /// This field is no longer in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryAttemptSucceeded")]
    public string? LatestDeliveryAttemptSucceeded { get; init; }

    /// <summary>
    /// This field is no longer in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeLoggingStarted")]
    public string? TimeLoggingStarted { get; init; }

    /// <summary>
    /// This field is no longer in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeLoggingStopped")]
    public string? TimeLoggingStopped { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
