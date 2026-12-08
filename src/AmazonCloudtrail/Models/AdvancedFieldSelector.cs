using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record AdvancedFieldSelector
{
    /// <summary>
    /// A field in a CloudTrail event record on which to filter events to be logged. For event data stores for CloudTrail Insights events, Config configuration items, Audit Manager evidence, or events outside of Amazon Web Services, the field is used only for selecting events as filtering is not supported. For more information, see AdvancedFieldSelector in the CloudTrail API Reference. Selectors don't support the use of wildcards like * . To match multiple values with a single condition, you may use StartsWith, EndsWith, NotStartsWith, or NotEndsWith to explicitly match the beginning or end of the eve
    /// </summary>
    [JsonPropertyName("Field")]
    public required string Field
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An operator that includes events that match the exact value of the event record field specified as the value of Field. This is the only valid operator that you can use with the readOnly, eventCategory, and resources.type fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Equals")]
    public IReadOnlyList<string>? EqualsValue { get; init; }

    /// <summary>
    /// An operator that includes events that match the first few characters of the event record field specified as the value of Field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartsWith")]
    public IReadOnlyList<string>? StartsWith { get; init; }

    /// <summary>
    /// An operator that includes events that match the last few characters of the event record field specified as the value of Field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndsWith")]
    public IReadOnlyList<string>? EndsWith { get; init; }

    /// <summary>
    /// An operator that excludes events that match the exact value of the event record field specified as the value of Field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotEquals")]
    public IReadOnlyList<string>? NotEquals { get; init; }

    /// <summary>
    /// An operator that excludes events that match the first few characters of the event record field specified as the value of Field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotStartsWith")]
    public IReadOnlyList<string>? NotStartsWith { get; init; }

    /// <summary>
    /// An operator that excludes events that match the last few characters of the event record field specified as the value of Field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotEndsWith")]
    public IReadOnlyList<string>? NotEndsWith { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdvancedFieldSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Field.ValueEquals(other.Field)
            && EqualsValue.ValueEquals(other.EqualsValue)
            && StartsWith.ValueEquals(other.StartsWith)
            && EndsWith.ValueEquals(other.EndsWith)
            && NotEquals.ValueEquals(other.NotEquals)
            && NotStartsWith.ValueEquals(other.NotStartsWith)
            && NotEndsWith.ValueEquals(other.NotEndsWith)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Field);
        hash.AddValue(EqualsValue);
        hash.AddValue(StartsWith);
        hash.AddValue(EndsWith);
        hash.AddValue(NotEquals);
        hash.AddValue(NotStartsWith);
        hash.AddValue(NotEndsWith);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
