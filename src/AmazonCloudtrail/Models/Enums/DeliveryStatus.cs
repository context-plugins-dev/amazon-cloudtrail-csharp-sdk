using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The delivery status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryStatus>))]
public sealed class DeliveryStatus : OpenStringEnum<DeliveryStatus>
{
    private DeliveryStatus(string value) : base(value)
    {
    }

    public static readonly DeliveryStatus Success = new("SUCCESS");

    public static readonly DeliveryStatus Failed = new("FAILED");

    public static readonly DeliveryStatus FailedSigningFile = new("FAILED_SIGNING_FILE");

    public static readonly DeliveryStatus Pending = new("PENDING");

    public static readonly DeliveryStatus ResourceNotFound = new("RESOURCE_NOT_FOUND");

    public static readonly DeliveryStatus AccessDenied = new("ACCESS_DENIED");

    public static readonly DeliveryStatus AccessDeniedSigningFile = new("ACCESS_DENIED_SIGNING_FILE");

    public static readonly DeliveryStatus Cancelled = new("CANCELLED");

    public static readonly DeliveryStatus Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<TResult> onFailedSigningFile,
        Func<TResult> onPending,
        Func<TResult> onResourceNotFound,
        Func<TResult> onAccessDenied,
        Func<TResult> onAccessDeniedSigningFile,
        Func<TResult> onCancelled,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ when this == FailedSigningFile => onFailedSigningFile(),
            _ when this == Pending => onPending(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == AccessDeniedSigningFile => onAccessDeniedSigningFile(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess,
        Action onFailed,
        Action onFailedSigningFile,
        Action onPending,
        Action onResourceNotFound,
        Action onAccessDenied,
        Action onAccessDeniedSigningFile,
        Action onCancelled,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else if (this == FailedSigningFile) onFailedSigningFile();
        else if (this == Pending) onPending();
        else if (this == ResourceNotFound) onResourceNotFound();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == AccessDeniedSigningFile) onAccessDeniedSigningFile();
        else if (this == Cancelled) onCancelled();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
