using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The maximum allowed size for events to be stored in the specified event data store. If you are using context key selectors, MaxEventSize must be set to Large.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaxEventSizePutEventConfigurationRequest>))]
public sealed class MaxEventSizePutEventConfigurationRequest : OpenStringEnum<MaxEventSizePutEventConfigurationRequest>
{
    private MaxEventSizePutEventConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly MaxEventSizePutEventConfigurationRequest Standard = new("Standard");

    public static readonly MaxEventSizePutEventConfigurationRequest Large = new("Large");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onLarge, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Large => onLarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onLarge, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Large) onLarge();
        else otherwise(Value);
    }
}
