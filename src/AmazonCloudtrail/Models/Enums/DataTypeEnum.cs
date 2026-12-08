using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Type of data points to return. Valid values are NonZeroData and FillWithZeros. The default is NonZeroData.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeEnum>))]
public sealed class DataTypeEnum : OpenStringEnum<DataTypeEnum>
{
    private DataTypeEnum(string value) : base(value)
    {
    }

    public static readonly DataTypeEnum FillWithZeros = new("FillWithZeros");

    public static readonly DataTypeEnum NonZeroData = new("NonZeroData");

    public TResult Match<TResult>(Func<TResult> onFillWithZeros,
        Func<TResult> onNonZeroData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FillWithZeros => onFillWithZeros(),
            _ when this == NonZeroData => onNonZeroData(),
            _ => otherwise(Value)
        };

    public void Match(Action onFillWithZeros, Action onNonZeroData, Action<string> otherwise)
    {
        if (this == FillWithZeros) onFillWithZeros();
        else if (this == NonZeroData) onNonZeroData();
        else otherwise(Value);
    }
}
