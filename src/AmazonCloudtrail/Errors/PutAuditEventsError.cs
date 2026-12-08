using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudtrail.Core.ErrorResponse;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models;

namespace AmazonCloudtrail.Errors;

public sealed class PutAuditEventsError : ApiError
{
    private readonly Optional<ChannelInsufficientPermission> _channelInsufficientPermissionValue;

    private PutAuditEventsError(Optional<ChannelInsufficientPermission> channelInsufficientPermissionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _channelInsufficientPermissionValue = channelInsufficientPermissionValue;
    }

    private static PutAuditEventsError AsChannelInsufficientPermission(ChannelInsufficientPermission value) =>
        new(Optional<ChannelInsufficientPermission>.Some(value), default);

    private static PutAuditEventsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetChannelInsufficientPermission([NotNullWhen(true)] out ChannelInsufficientPermission? value) =>
        _channelInsufficientPermissionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ChannelInsufficientPermission, TResult> onChannelInsufficientPermission,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetChannelInsufficientPermission(
                out var channelInsufficientPermissionValue) => onChannelInsufficientPermission(
                channelInsufficientPermissionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PutAuditEventsError)} holds no value.")
        };

    public void Match(Action<ChannelInsufficientPermission> onChannelInsufficientPermission, Action<RawError> otherwise)
    {
        if (TryGetChannelInsufficientPermission(
            out var channelInsufficientPermissionValue)) onChannelInsufficientPermission(
            channelInsufficientPermissionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PutAuditEventsError)} holds no value.");
    }

    private static Task<PutAuditEventsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ChannelInsufficientPermission>().As(AsChannelInsufficientPermission),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PutAuditEventsError> Response { get; } = new(Create);
}
