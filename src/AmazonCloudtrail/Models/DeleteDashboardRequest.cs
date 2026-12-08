using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record DeleteDashboardRequest
{
    /// <summary>
    /// The name or ARN for the dashboard.
    /// </summary>
    [JsonPropertyName("DashboardId")]
    public required string DashboardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
