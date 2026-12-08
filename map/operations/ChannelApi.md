<!-- Generated file — do not edit; regenerated with the SDK. -->

# ChannelApi — operations

Accessor: `client.ChannelApi` · Source: `src/AmazonCloudtrail/Api/ChannelApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateChannel(CreateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateChannelOperationRequest` | `src/AmazonCloudtrail/Requests/ChannelApi/CreateChannelOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonCloudtrail/Models/Enums/XAmzTarget.cs` |
| `CreateChannelError` | `src/AmazonCloudtrail/Errors/CreateChannelError.cs` |

### DeleteChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteChannel(DeleteChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteChannelOperationRequest` | `src/AmazonCloudtrail/Requests/ChannelApi/DeleteChannelOperationRequest.cs` |
| `XAmzTargetDeleteChannel` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDeleteChannel.cs` |
| `DeleteChannelError` | `src/AmazonCloudtrail/Errors/DeleteChannelError.cs` |

### GetChannel

- **Auth**: `options.Sigv4`
- **Signature**: `GetChannel(GetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChannelOperationRequest` | `src/AmazonCloudtrail/Requests/ChannelApi/GetChannelOperationRequest.cs` |
| `XAmzTargetGetChannel` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetChannel.cs` |
| `GetChannelError` | `src/AmazonCloudtrail/Errors/GetChannelError.cs` |

### ListChannels

- **Auth**: `options.Sigv4`
- **Signature**: `ListChannels(ListChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListChannelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListChannelsOperationRequest` | `src/AmazonCloudtrail/Requests/ChannelApi/ListChannelsOperationRequest.cs` |
| `XAmzTargetListChannels` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListChannels.cs` |
| `ListChannelsError` | `src/AmazonCloudtrail/Errors/ListChannelsError.cs` |

### UpdateChannel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateChannel(UpdateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateChannelOperationRequest` | `src/AmazonCloudtrail/Requests/ChannelApi/UpdateChannelOperationRequest.cs` |
| `XAmzTargetUpdateChannel` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetUpdateChannel.cs` |
| `UpdateChannelError` | `src/AmazonCloudtrail/Errors/UpdateChannelError.cs` |

