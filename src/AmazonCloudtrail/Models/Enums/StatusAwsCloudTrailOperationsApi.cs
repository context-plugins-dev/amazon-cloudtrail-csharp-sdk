using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The status of the import.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudTrailOperationsApi>))]
public sealed class StatusAwsCloudTrailOperationsApi : OpenStringEnum<StatusAwsCloudTrailOperationsApi>
{
    private StatusAwsCloudTrailOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudTrailOperationsApi Failed = new("FAILED");

    public static readonly StatusAwsCloudTrailOperationsApi Retry = new("RETRY");

    public static readonly StatusAwsCloudTrailOperationsApi Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onRetry,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Retry => onRetry(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onRetry, Action onSucceeded, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Retry) onRetry();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
