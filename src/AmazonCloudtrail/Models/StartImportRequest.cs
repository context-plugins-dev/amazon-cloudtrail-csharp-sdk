using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record StartImportRequest
{
    /// <summary>
    /// The ARN of the destination event data store. Use this parameter for a new import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<string>? Destinations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportSource")]
    public ImportSource? ImportSource { get; init; }

    /// <summary>
    /// Use with EndEventTime to bound a StartImport request, and limit imported trail events to only those events logged within a specified time period. When you specify a time range, CloudTrail checks the prefix and log file names to verify the names contain a date between the specified StartEventTime and EndEventTime before attempting to import events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartEventTime")]
    public DateTimeOffset? StartEventTime { get; init; }

    /// <summary>
    /// Use with StartEventTime to bound a StartImport request, and limit imported trail events to only those events logged within a specified time period. When you specify a time range, CloudTrail checks the prefix and log file names to verify the names contain a date between the specified StartEventTime and EndEventTime before attempting to import events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndEventTime")]
    public DateTimeOffset? EndEventTime { get; init; }

    /// <summary>
    /// The ID of the import. Use this parameter when you are retrying an import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportId")]
    public string? ImportId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartImportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Destinations.ValueEquals(other.Destinations)
            && ImportSource.ValueEquals(other.ImportSource)
            && StartEventTime.ValueEquals(other.StartEventTime)
            && EndEventTime.ValueEquals(other.EndEventTime)
            && ImportId.ValueEquals(other.ImportId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Destinations);
        hash.AddValue(ImportSource);
        hash.AddValue(StartEventTime);
        hash.AddValue(EndEventTime);
        hash.AddValue(ImportId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
