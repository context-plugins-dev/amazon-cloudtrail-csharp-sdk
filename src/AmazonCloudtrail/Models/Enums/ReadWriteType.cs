using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Specify if you want your trail to log read-only events, write-only events, or all. For example, the EC2 GetConsoleOutput is a read-only API operation and RunInstances is a write-only API operation. By default, the value is All.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReadWriteType>))]
public sealed class ReadWriteType : OpenStringEnum<ReadWriteType>
{
    private ReadWriteType(string value) : base(value)
    {
    }

    public static readonly ReadWriteType ReadOnly = new("ReadOnly");

    public static readonly ReadWriteType WriteOnly = new("WriteOnly");

    public static readonly ReadWriteType All = new("All");

    public TResult Match<TResult>(Func<TResult> onReadOnly,
        Func<TResult> onWriteOnly,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReadOnly => onReadOnly(),
            _ when this == WriteOnly => onWriteOnly(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onReadOnly, Action onWriteOnly, Action onAll, Action<string> otherwise)
    {
        if (this == ReadOnly) onReadOnly();
        else if (this == WriteOnly) onWriteOnly();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
